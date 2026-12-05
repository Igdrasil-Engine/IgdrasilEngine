using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using System.ComponentModel;
using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

/// <summary>One-shot external RGBA8 image writer on a single in-order CL queue. Caller-owned OS handles remain pinned until disposal.</summary>
public unsafe sealed class ExternalImageWriteSession : IDisposable, IPointable<nint>
{
    private readonly ExternalObjectFunctions _api;
    private readonly nint _context;
    private readonly SafeHandle[] _handles;
    private readonly bool[] _retained = new bool[3];
    private readonly object _gate = new();
    private nint _image, _toCompute, _toGraphics, _queue, _completion;
    // 0 imported, 1 acquired, 2 released, 3 faulted, 4 disposed.
    private int _state;
    private bool _ownsNative;

    /// <summary>Image width.</summary>
    public uint Width { get; }
    /// <summary>Image height.</summary>
    public uint Height { get; }
    /// <summary>True after memory release, completion signal and queue flush were successfully enqueued.</summary>
    public bool IsReleased { get { lock (_gate) return _state == 2; } }

    /// <summary>Nonblocking completion query for this image write, not for unrelated later commands on the queue.</summary>
    public bool IsWriteComplete
    {
        get
        {
            lock (_gate)
            {
                if (_state != 2 || _completion == 0) return false;
                int status = 0;
                ExternalObjectFunctions.Check(ComputeManager.Cl.GetEventInfo(_completion, EventInfo.CommandExecutionStatus, (nuint)sizeof(int), &status, null), "QueryExternalWriteCompletion");
                if (status < 0) ExternalObjectFunctions.Check(status, "ExternalWriteExecution");
                return status == 0;
            }
        }
    }

    /// <summary>Imports a dedicated OS opaque Vulkan RGBA8 UNORM image and two binary semaphores.</summary>
    /// <param name="device">Exact physical device matching the exporting graphics device.</param>
    /// <param name="memory">Owned by caller; pinning prevents closure while imported.</param>
    /// <param name="toCompute">Graphics release semaphore.</param>
    /// <param name="toGraphics">Compute completion semaphore.</param>
    /// <param name="width">Image width.</param>
    /// <param name="height">Image height.</param>
    public ExternalImageWriteSession(ComputeDevice device, SafeHandle memory, SafeHandle toCompute, SafeHandle toGraphics, uint width, uint height)
    {
        ArgumentNullException.ThrowIfNull(device);
        ArgumentNullException.ThrowIfNull(memory);
        ArgumentNullException.ThrowIfNull(toCompute);
        ArgumentNullException.ThrowIfNull(toGraphics);
        if ((!OperatingSystem.IsWindows() && !OperatingSystem.IsLinux()) || !Environment.Is64BitProcess)
            throw new PlatformNotSupportedException("External image import requires Windows or Linux x64.");
        if (width == 0 || height == 0) throw new ArgumentOutOfRangeException(nameof(width));
        _api = new ExternalObjectFunctions(ComputeDeviceDescriptor.Describe(device));
        _context = ((IPointable<nint>)device.Context).Pointer;
        Width = width; Height = height;
        _handles = [memory, toCompute, toGraphics];
        try
        {
            for (var i = 0; i < _handles.Length; ++i)
            {
                if (_handles[i].IsClosed || _handles[i].IsInvalid) throw new ArgumentException("An external OS handle is invalid.");
                _handles[i].DangerousAddRef(ref _retained[i]);
            }
            var target = ((IPointable<nint>)device).Pointer;
            using var importedMemory = OperatingSystem.IsLinux() ? DuplicateForImport(memory) : null;
            nint* properties = stackalloc nint[] { OperatingSystem.IsLinux() ? 0x2060 : 0x2061,
                (importedMemory ?? memory).DangerousGetHandle(), 0x2051, target, 0, 0 };
            var format = new ImageFormat { ImageChannelOrder = (ChannelOrder)0x10B5, ImageChannelDataType = (ChannelType)0x10D2 };
            var description = new ImageDesc { ImageType = (MemObjectType)0x10F1, ImageWidth = width, ImageHeight = height };
            int error;
            _image = ComputeManager.Cl.CreateImageWithProperties(_context, (MemProperties*)properties, MemFlags.ReadWrite, &format, &description, null, &error);
            ExternalObjectFunctions.Check(error, "ImportExternalImage");
            if (_image == 0) throw new InvalidOperationException("OpenCL returned an empty external image.");
            // Successful opaque-FD import transfers ownership to CL. Keep the
            // original caller-owned FD alive and transfer only our duplicate.
            importedMemory?.SetHandleAsInvalid();
            _toCompute = ImportSemaphore(toCompute);
            _toGraphics = ImportSemaphore(toGraphics);
            _ownsNative = true;
        }
        catch { ReleaseObjects(); throw; }
    }

    private nint ImportSemaphore(SafeHandle handle)
    {
        using var imported = OperatingSystem.IsLinux() ? DuplicateForImport(handle) : null;
        nint* properties = stackalloc nint[] { 0x203D, 1, OperatingSystem.IsLinux() ? 0x2055 : 0x2056,
            (imported ?? handle).DangerousGetHandle(), 0 };
        int error;
        var result = _api.CreateSemaphore(_context, properties, &error);
        if (error != 0)
        {
            if (result != 0) _api.ReleaseSemaphore(result);
            ExternalObjectFunctions.Check(error, "ImportExternalSemaphore");
        }
        if (result == 0) throw new InvalidOperationException("OpenCL returned an empty external semaphore.");
        imported?.SetHandleAsInvalid();
        return result;
    }

    /// <summary>Enqueues graphics-complete wait and external memory acquisition. All writes must use this same in-order queue.</summary>
    /// <param name="queue">Queue in the importing context.</param>
    public void BeginWrite(CommandQueue queue)
    {
        ArgumentNullException.ThrowIfNull(queue);
        lock (_gate)
        {
            if (_state != 0) throw new InvalidOperationException("External image can be acquired only once.");
            if (((IPointable<nint>)queue.Device.Context).Pointer != _context) throw new ArgumentException("Queue belongs to a different OpenCL context.", nameof(queue));
            var pointer = ((IPointable<nint>)queue).Pointer;
            ulong flags = 0;
            ExternalObjectFunctions.Check(ComputeManager.Cl.GetCommandQueueInfo(pointer, CommandQueueInfo.Properties, (nuint)sizeof(ulong), &flags, null), "QueryQueueProperties");
            if ((flags & 1) != 0) throw new ArgumentException("External image write sessions require an in-order queue.", nameof(queue));
            ExternalObjectFunctions.Check(ComputeManager.Cl.RetainCommandQueue(pointer), "RetainExternalWriteQueue");
            _queue = pointer;
            try
            {
                var semaphore = _toCompute;
                ExternalObjectFunctions.Check(_api.WaitSemaphore(_queue, 1, &semaphore, null, 0, null, null), "WaitGraphicsComplete");
                var image = _image;
                ExternalObjectFunctions.Check(_api.AcquireMemory(_queue, 1, &image, 0, null, null), "AcquireExternalImage");
                _state = 1;
            }
            catch { _state = 3; throw; }
        }
    }

    /// <summary>Enqueues external memory release and signals compute-complete; does not wait on the CPU.</summary>
    public void EndWrite()
    {
        lock (_gate)
        {
            if (_state != 1) throw new InvalidOperationException("External image is not acquired for writing.");
            try
            {
                ReleaseImage();
                var semaphore = _toGraphics;
                nint completion = 0;
                var error = _api.SignalSemaphore(_queue, 1, &semaphore, null, 0, null, &completion);
                if (error != 0 && completion != 0) ComputeManager.Cl.ReleaseEvent(completion);
                ExternalObjectFunctions.Check(error, "SignalComputeComplete");
                if (_completion != 0) ComputeManager.Cl.ReleaseEvent(_completion);
                _completion = completion;
                ExternalObjectFunctions.Check(ComputeManager.Cl.Flush(_queue), "FlushExternalWrite");
                _state = 2;
            }
            catch { _state = 3; throw; }
        }
    }

    /// <summary>Checks that image commands use the same in-order queue which acquired this session.</summary>
    /// <param name="queue">Intended image-writing queue.</param>
    /// <returns>True only while acquired on this exact queue.</returns>
    public bool IsAcquiredBy(CommandQueue queue)
    {
        ArgumentNullException.ThrowIfNull(queue);
        lock (_gate) return _state == 1 && _queue == ((IPointable<nint>)queue).Pointer;
    }

    nint IPointable<nint>.Pointer
    {
        get
        {
            lock (_gate)
            {
                if (_state != 1) throw new InvalidOperationException("Image binding is valid only between BeginWrite and EndWrite.");
                return _image;
            }
        }
    }

    private void ReleaseImage()
    {
        var image = _image;
        nint completion = 0;
        var error = _api.ReleaseMemory(_queue, 1, &image, 0, null, &completion);
        if (error != 0 && completion != 0) ComputeManager.Cl.ReleaseEvent(completion);
        ExternalObjectFunctions.Check(error, "ReleaseExternalImage");
        if (_completion != 0) ComputeManager.Cl.ReleaseEvent(_completion);
        _completion = completion;
    }

    /// <summary>Completes queued work before releasing imported objects. This teardown operation may block.</summary>
    public void Dispose()
    {
        lock (_gate)
        {
            if (_state == 4) return;
            try
            {
                if (_state == 1)
                {
                    try { ReleaseImage(); }
                    catch { _state = 3; throw; }
                }
            }
            finally
            {
                try
                {
                    if (_queue != 0)
                    {
                        if (_state == 3 || _completion == 0) ExternalObjectFunctions.Check(ComputeManager.Cl.Finish(_queue), "FinishExternalWriteTeardown");
                        else
                        {
                            var completion = _completion;
                            ExternalObjectFunctions.Check(ComputeManager.Cl.Flush(_queue), "FlushExternalWriteTeardown");
                            ExternalObjectFunctions.Check(ComputeManager.Cl.WaitForEvents(1, &completion), "WaitExternalWriteTeardown");
                        }
                    }
                }
                finally
                {
                    _state = 4;
                    _ownsNative = false;
                    ReleaseObjects();
                    GC.SuppressFinalize(this);
                }
            }
        }
    }

    internal static SafeFileHandle DuplicateForImport(SafeHandle handle)
    {
        // F_DUPFD_CLOEXEC: preserve caller ownership and prevent inheritance by
        // shader compiler child processes. Minimum 3 avoids standard stream FDs.
        var fd = Fcntl(checked((int)handle.DangerousGetHandle()), 1030, 3);
        if (fd < 0) throw new Win32Exception(Marshal.GetLastWin32Error(), "Cannot duplicate an external Vulkan FD.");
        return new SafeFileHandle(fd, ownsHandle: true);
    }

    [DllImport("libc", EntryPoint = "fcntl", SetLastError = true)]
    private static extern int Fcntl(int fd, int command, int minimum);

    private void ReleaseObjects()
    {
        if (_completion != 0) { ComputeManager.Cl.ReleaseEvent(_completion); _completion = 0; }
        if (_toGraphics != 0) { _api.ReleaseSemaphore(_toGraphics); _toGraphics = 0; }
        if (_toCompute != 0) { _api.ReleaseSemaphore(_toCompute); _toCompute = 0; }
        if (_image != 0) { ComputeManager.Cl.ReleaseMemObject(_image); _image = 0; }
        if (_queue != 0) { ComputeManager.Cl.ReleaseCommandQueue(_queue); _queue = 0; }
        for (var i = _handles.Length - 1; i >= 0; --i)
            if (_retained[i]) { _handles[i].DangerousRelease(); _retained[i] = false; }
    }

    ~ExternalImageWriteSession()
    {
        if (!_ownsNative) return;
        // Never block the CLR finalizer thread on GPU work. Deterministic Dispose remains preferred.
        ThreadPool.UnsafeQueueUserWorkItem<ExternalImageWriteSession>(static owner =>
        {
            try { owner.Dispose(); } catch { /* Device loss may prevent a successful wait during finalization. */ }
        }, this, preferLocal: false);
    }
}
