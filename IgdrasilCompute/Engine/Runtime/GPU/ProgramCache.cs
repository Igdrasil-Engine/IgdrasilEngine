using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using IgdrasilEngine.Engine.Exceptions;
using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

/// <summary>Bounded executable cache for one live OpenCL context and device. Kernels are never shared.</summary>
public sealed class ProgramCache : IDisposable
{
    private static readonly ConditionalWeakTable<ComputeContext, Dictionary<nint, ProgramCache>> Shared = new();
    private ComputeDevice _device;
    private readonly string _identity;
    private readonly ProgramBinaryCache _disk;
    private readonly int _capacity;
    private readonly object _gate = new();
    private readonly Dictionary<string, (Program Program, LinkedListNode<string> Node)> _programs = new();
    private readonly LinkedList<string> _recency = new();
    private bool _disposed;
    private long _sourceBuilds, _binaryLoads, _memoryHits;

    /// <summary>Number of successful source builds in this cache instance.</summary>
    public long SourceBuildCount => Interlocked.Read(ref _sourceBuilds);
    /// <summary>Number of successful persistent binary loads.</summary>
    public long BinaryLoadCount => Interlocked.Read(ref _binaryLoads);
    /// <summary>Number of acquisitions served from the live executable cache.</summary>
    public long MemoryHitCount => Interlocked.Read(ref _memoryHits);
    /// <summary>Number of executables currently retained by the cache.</summary>
    public int CachedProgramCount { get { lock (_gate) return _programs.Count; } }

    /// <summary>Creates an explicitly owned cache. Live leases survive eviction and cache disposal.</summary>
    /// <param name="device">Exact target device; its context must remain alive during acquisition.</param>
    /// <param name="directory">Binary directory; null selects local application data, empty disables disk caching.</param>
    /// <param name="capacity">Maximum number of live executables.</param>
    /// <param name="maxDiskBytes">Approximate shared disk budget, enforced after writes.</param>
    public ProgramCache(ComputeDevice device, string? directory = null, int capacity = 64, long maxDiskBytes = 256L * 1024 * 1024)
    {
        ArgumentNullException.ThrowIfNull(device);
        if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
        if (maxDiskBytes < 1) throw new ArgumentOutOfRangeException(nameof(maxDiskBytes));
        _device = device;
        _identity = Identity(device);
        _capacity = capacity;
        directory ??= Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Igdrasil", "OpenCL", "Programs");
        _disk = new ProgramBinaryCache(directory.Length == 0 ? null : Path.GetFullPath(directory), maxDiskBytes);
    }

    /// <summary>Gets the default cache scoped to this context/device. Context disposal releases its cache ownership.</summary>
    /// <param name="device">Target device.</param>
    /// <returns>The shared cache. Do not dispose it while other callers still acquire from it.</returns>
    public static ProgramCache ForDevice(ComputeDevice device)
    {
        ArgumentNullException.ThrowIfNull(device);
        _ = ((IPointable<nint>)device.Context).Pointer;
        var key = ((IPointable<nint>)device).Pointer;
        var caches = Shared.GetValue(device.Context, _ => new());
        lock (caches)
        {
            if (!caches.TryGetValue(key, out var cache) || !cache.TryUseDevice(device))
                caches[key] = cache = new ProgramCache(device);
            return cache;
        }
    }

    /// <summary>Retains an executable, compiling identical concurrent requests at most once.</summary>
    /// <param name="source">Complete source including the common library and generated kernel.</param>
    /// <param name="options">Exact compiler options, snapshotted on entry.</param>
    /// <returns>An independent lease. Create a private kernel from it for each executor.</returns>
    public ProgramLease Acquire(string source, ProgramBuildOptions? options = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        var buildOptions = new ProgramBuildOptions { Options = (options ?? ProgramBuildOptions.Default).ToString() };
        var keyData = JsonSerializer.Serialize(new[] { "igdrasil-cl-cache-v2", _identity, buildOptions.Options, source });
        var key = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(keyData)));
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            _ = ((IPointable<nint>)_device.Context).Pointer;
            _ = ((IPointable<nint>)_device).Pointer;
            if (_programs.TryGetValue(key, out var cached))
            {
                _recency.Remove(cached.Node);
                _recency.AddLast(cached.Node);
                Interlocked.Increment(ref _memoryHits);
                return new ProgramLease(cached.Program.Retain(), key, ProgramCacheOrigin.Memory);
            }
            Program? program = null;
            var origin = ProgramCacheOrigin.Source;
            var binary = _disk.Read(key);
            if (binary != null)
            {
                try { program = Program.FromBinary(_device, binary, buildOptions); }
                catch (ComputeException) { }
                if (program != null)
                {
                    origin = ProgramCacheOrigin.Binary;
                    Interlocked.Increment(ref _binaryLoads);
                }
            }
            if (program == null)
            {
                program = new Program(_device, source, buildOptions);
                Interlocked.Increment(ref _sourceBuilds);
                try { if (_disk.IsEnabled) _disk.Write(key, program.GetBinary()); }
                catch (ComputeException) { }
            }
            _programs.Add(key, (program, _recency.AddLast(key)));
            while (_programs.Count > _capacity)
            {
                var oldest = _recency.First!;
                _recency.RemoveFirst();
                _programs.Remove(oldest.Value, out var entry);
                entry.Program.Dispose();
            }
            return new ProgramLease(program.Retain(), key, origin);
        }
    }

    internal static void ReleaseContext(ComputeContext context)
    {
        if (!Shared.TryGetValue(context, out var caches)) return;
        lock (caches)
        {
            foreach (var cache in caches.Values) cache.Dispose();
            caches.Clear();
            Shared.Remove(context);
        }
    }

    private bool TryUseDevice(ComputeDevice device)
    {
        lock (_gate)
        {
            if (_disposed) return false;
            // Another managed wrapper may represent the same live native device.
            _device = device;
            return true;
        }
    }

    private static unsafe string Identity(ComputeDevice device)
    {
        var pointer = ((IPointable<nint>)device).Pointer;
        var values = new List<string>();
        // CL_DEVICE_OPENCL_C_VERSION; Silk names this token differently across releases.
        const DeviceInfo openClCVersion = (DeviceInfo)0x103D;
        foreach (var property in new[] { DeviceInfo.Vendor, DeviceInfo.Name, DeviceInfo.DriverVersion, DeviceInfo.Version, openClCVersion, DeviceInfo.Extensions })
        {
            var error = ComputeManager.Cl.GetDeviceInfo(pointer, property, 0, null, out var size);
            if (error != 0) throw new ComputeException((ErrorCodes)error, "GetDeviceCacheIdentity");
            var bytes = new byte[checked((int)size)];
            fixed (byte* data = bytes) error = ComputeManager.Cl.GetDeviceInfo(pointer, property, size, data, null);
            if (error != 0) throw new ComputeException((ErrorCodes)error, "GetDeviceCacheIdentity");
            values.Add(Encoding.UTF8.GetString(bytes).TrimEnd('\0'));
        }
        nint platform = 0;
        var result = ComputeManager.Cl.GetDeviceInfo(pointer, DeviceInfo.Platform, (nuint)sizeof(nint), &platform, null);
        if (result != 0) throw new ComputeException((ErrorCodes)result, "GetDevicePlatform");
        foreach (var property in new[] { PlatformInfo.Vendor, PlatformInfo.Name, PlatformInfo.Version })
        {
            result = ComputeManager.Cl.GetPlatformInfo(platform, property, 0, null, out var size);
            if (result != 0) throw new ComputeException((ErrorCodes)result, "GetPlatformCacheIdentity");
            var bytes = new byte[checked((int)size)];
            fixed (byte* data = bytes) result = ComputeManager.Cl.GetPlatformInfo(platform, property, size, data, null);
            if (result != 0) throw new ComputeException((ErrorCodes)result, "GetPlatformCacheIdentity");
            values.Add(Encoding.UTF8.GetString(bytes).TrimEnd('\0'));
        }
        return JsonSerializer.Serialize(values);
    }

    /// <summary>Evicts retained executables. Existing leases remain valid; subsequent acquisitions fail.</summary>
    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed) return;
            _disposed = true;
            foreach (var entry in _programs.Values) entry.Program.Dispose();
            _programs.Clear();
            _recency.Clear();
        }
    }
}
