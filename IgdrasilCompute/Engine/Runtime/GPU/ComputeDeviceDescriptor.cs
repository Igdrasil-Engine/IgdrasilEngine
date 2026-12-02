using System.Collections.Frozen;
using System.Text;
using IgdrasilEngine.Engine.Exceptions;
using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

/// <summary>Immutable identity and advertised capabilities of an enumerated physical OpenCL device.</summary>
public sealed class ComputeDeviceDescriptor
{
    internal nint Device { get; }
    internal nint Platform { get; }
    private readonly byte[] _uuid;

    /// <summary>Driver-reported physical device name.</summary>
    public string Name { get; }
    /// <summary>Device vendor.</summary>
    public string Vendor { get; }
    /// <summary>Driver version, relevant to persistent binary compatibility.</summary>
    public string DriverVersion { get; }
    /// <summary>Advertised extensions; this is not proof of external format/handle compatibility.</summary>
    public IReadOnlySet<string> Extensions { get; }
    /// <summary>Whether CL_DEVICE_DOUBLE_FP_CONFIG reports support for double-precision arithmetic.</summary>
    public bool SupportsDoublePrecision { get; }
    /// <summary>Raw device UUID in Khronos byte order, or empty if unavailable. Do not convert through Guid byte order.</summary>
    public ReadOnlyMemory<byte> DeviceUuid => _uuid;
    /// <summary>Whether the driver advertises the base Windows memory/semaphore interop extension set.</summary>
    public bool AdvertisesWin32Interop => OperatingSystem.IsWindows() && _uuid.Length == 16 &&
        Extensions.Contains("cl_khr_external_memory") && Extensions.Contains("cl_khr_external_memory_win32") &&
        Extensions.Contains("cl_khr_semaphore") && Extensions.Contains("cl_khr_external_semaphore") &&
        Extensions.Contains("cl_khr_external_semaphore_win32");

    /// <summary>Whether the device advertises Linux opaque-FD memory and semaphore imports.</summary>
    public bool AdvertisesOpaqueFdInterop => OperatingSystem.IsLinux() && _uuid.Length == 16 &&
        Extensions.Contains("cl_khr_external_memory") && Extensions.Contains("cl_khr_external_memory_opaque_fd") &&
        Extensions.Contains("cl_khr_semaphore") && Extensions.Contains("cl_khr_external_semaphore") &&
        Extensions.Contains("cl_khr_external_semaphore_opaque_fd");
    /// <summary>External-object support for this process's operating system.</summary>
    public bool AdvertisesExternalInterop => AdvertisesWin32Interop || AdvertisesOpaqueFdInterop;
    /// <summary>Whether this is an OpenCL GPU, rather than a CPU implementation such as PoCL.</summary>
    public bool IsGpu { get; }
    /// <summary>Whether device memory is shared with the host; used to prefer discrete GPUs.</summary>
    public bool HostUnifiedMemory { get; }
    /// <summary>Driver-reported platform name for startup diagnostics.</summary>
    public string PlatformName { get; }

    internal ComputeDeviceDescriptor(nint device, nint platform)
    {
        Device = device;
        Platform = platform;
        Name = Text(device, DeviceInfo.Name);
        IsGpu = ((DeviceType)BitConverter.ToUInt64(Query(device, DeviceInfo.Type)) & DeviceType.Gpu) != 0;
        HostUnifiedMemory = BitConverter.ToUInt32(Query(device, DeviceInfo.HostUnifiedMemory)) != 0;
        PlatformName = PlatformText(platform);
        Vendor = Text(device, DeviceInfo.Vendor);
        DriverVersion = Text(device, DeviceInfo.DriverVersion);
        Extensions = Text(device, DeviceInfo.Extensions).Split(' ', StringSplitOptions.RemoveEmptyEntries).ToFrozenSet(StringComparer.Ordinal);
        SupportsDoublePrecision = QueryDoublePrecision(device);
        _uuid = Extensions.Contains("cl_khr_device_uuid") ? Query(device, (DeviceInfo)0x106A) : [];
        if (_uuid.Length != 0 && _uuid.Length != 16) throw new InvalidOperationException("Invalid CL device UUID size.");
    }

    /// <summary>Tests an exact raw UUID from another graphics API without a name-based fallback.</summary>
    /// <param name="uuid">Sixteen device identity bytes.</param>
    /// <returns>True only for a matching complete UUID.</returns>
    public bool MatchesUuid(ReadOnlySpan<byte> uuid) => uuid.Length == 16 && _uuid.AsSpan().SequenceEqual(uuid);

    /// <summary>Queries the physical identity of a device already selected by an existing context.</summary>
    /// <param name="device">Live device wrapper.</param>
    /// <returns>An immutable descriptor for its actual physical device.</returns>
    public static unsafe ComputeDeviceDescriptor Describe(ComputeDevice device)
    {
        ArgumentNullException.ThrowIfNull(device);
        var pointer = ((IPointable<nint>)device).Pointer;
        nint platform = 0;
        Check(ComputeManager.Cl.GetDeviceInfo(pointer, DeviceInfo.Platform, (nuint)sizeof(nint), &platform, null), "QueryOpenClPlatform");
        return new ComputeDeviceDescriptor(pointer, platform);
    }

    /// <summary>Enumerates all physical devices on all OpenCL platforms without creating a context.</summary>
    /// <returns>Immutable descriptors. A platform with no devices contributes no entries.</returns>
    public static unsafe IReadOnlyList<ComputeDeviceDescriptor> Enumerate()
    {
        var error = ComputeManager.Cl.GetPlatformIDs(0, null, out var count);
        if (error == -1001) return []; // CL_PLATFORM_NOT_FOUND_KHR.
        Check(error, "EnumerateOpenClPlatforms");
        var platforms = new nint[count];
        fixed (nint* data = platforms) Check(ComputeManager.Cl.GetPlatformIDs(count, data, null), "EnumerateOpenClPlatforms");
        var result = new List<ComputeDeviceDescriptor>();
        foreach (var platform in platforms)
        {
            error = ComputeManager.Cl.GetDeviceIDs(platform, DeviceType.All, 0, null, out var deviceCount);
            if (error == (int)ErrorCodes.DeviceNotFound) continue;
            Check(error, "EnumerateOpenClDevices");
            var devices = new nint[deviceCount];
            fixed (nint* data = devices)
                Check(ComputeManager.Cl.GetDeviceIDs(platform, DeviceType.All, deviceCount, data, null), "EnumerateOpenClDevices");
            foreach (var device in devices) result.Add(new ComputeDeviceDescriptor(device, platform));
        }
        return result.AsReadOnly();
    }

    private static unsafe string PlatformText(nint platform)
    {
        Check(ComputeManager.Cl.GetPlatformInfo(platform, PlatformInfo.Name, 0, null, out var size), "QueryOpenClPlatformName");
        var bytes = new byte[checked((int)size)];
        fixed (byte* data = bytes)
            Check(ComputeManager.Cl.GetPlatformInfo(platform, PlatformInfo.Name, size, data, null), "QueryOpenClPlatformName");
        return Encoding.UTF8.GetString(bytes).TrimEnd('\0');
    }

    private static unsafe bool QueryDoublePrecision(nint device)
    {
        ulong capabilities = 0;
        var error = ComputeManager.Cl.GetDeviceInfo(device, DeviceInfo.DoubleFPConfig,
            (nuint)sizeof(ulong), &capabilities, null);
        return error == (int)ErrorCodes.Success && capabilities != 0;
    }

    private static string Text(nint device, DeviceInfo property) => Encoding.UTF8.GetString(Query(device, property)).TrimEnd('\0');

    private static unsafe byte[] Query(nint device, DeviceInfo property)
    {
        Check(ComputeManager.Cl.GetDeviceInfo(device, property, 0, null, out var size), "QueryOpenClDevice");
        var result = new byte[checked((int)size)];
        fixed (byte* data = result)
            Check(ComputeManager.Cl.GetDeviceInfo(device, property, size, data, null), "QueryOpenClDevice");
        return result;
    }

    private static void Check(int error, string operation)
    {
        if (error != 0) throw new ComputeException((ErrorCodes)error, operation);
    }
}
