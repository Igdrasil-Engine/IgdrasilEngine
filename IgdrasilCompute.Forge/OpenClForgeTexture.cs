using IgdrasilEngine.Engine.Bifrost.Forge;
using System.Runtime.InteropServices;

namespace IgdrasilEngine.Engine.Runtime.GPU.Forge;

/// <summary>Optional Forge/OpenCL adapter for one compute write followed by immutable graphics publication. No CPU pixel transfer.</summary>
public sealed class OpenClForgeTexture : IDisposable
{
    private readonly ForgeTexture _texture;
    private readonly ForgeExternalTextureHandles _handles;
    private readonly ExternalImageWriteSession _writer;
    private readonly SafeHandle _nativeOwner;
    private bool _retainedOwner;
    private readonly int _renderThread = Environment.CurrentManagedThreadId;
    private bool _published;
    private bool _disposed;

    /// <summary>Image width.</summary>
    public uint Width => _handles.Width;
    /// <summary>Image height.</summary>
    public uint Height => _handles.Height;
    /// <summary>Kernel image argument, valid only between BeginWrite and Publish, on the acquired queue.</summary>
    public IPointable<nint> Image => _writer;
    /// <summary>Nonblocking check used to retire the compute adapter without waiting on later queue work.</summary>
    public bool IsWriteComplete => _writer.IsWriteComplete;

    /// <summary>Creates and imports a shared image on the rendering thread, validating the exact physical GPU match.</summary>
    /// <param name="graphics">Initialized Forge context with an opened window.</param>
    /// <param name="device">OpenCL device matched to Forge by UUID.</param>
    /// <param name="width">Image width.</param>
    /// <param name="height">Image height.</param>
    public OpenClForgeTexture(ForgeContext graphics, ComputeDevice device, uint width, uint height)
    {
        ArgumentNullException.ThrowIfNull(graphics);
        ArgumentNullException.ThrowIfNull(device);
        var identity = graphics.GetDeviceInteropInfo();
        var selected = ComputeDeviceDescriptor.Describe(device);
        if (!selected.MatchesUuid(identity.DeviceUuid.Span)) throw new ArgumentException("Forge and OpenCL use different physical devices.", nameof(device));
        if (!identity.SupportsRgba8ImageExport || !identity.SupportsSemaphoreExport || !selected.AdvertisesExternalInterop)
            throw new PlatformNotSupportedException("Direct shared RGBA8 image/semaphore interop is unavailable.");
        _texture = graphics.CreateExternalTexture(width, height);
        _nativeOwner = _texture.Handle;
        try
        {
            _nativeOwner.DangerousAddRef(ref _retainedOwner);
            _handles = _texture.ExportExternalHandles();
            try { _writer = new ExternalImageWriteSession(device, _handles.Memory, _handles.ToCompute, _handles.ToGraphics, _handles.Width, _handles.Height); }
            catch { _handles.Dispose(); throw; }
        }
        catch
        {
            if (_retainedOwner) { _nativeOwner.DangerousRelease(); _retainedOwner = false; }
            _texture.Dispose();
            throw;
        }
    }

    /// <summary>Enqueues compute acquisition. May run on a worker; all image writes must use this same queue.</summary>
    /// <param name="queue">In-order queue in the importing context.</param>
    public void BeginWrite(CommandQueue queue)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _writer.BeginWrite(queue);
    }

    /// <summary>Releases compute ownership, flushes its signal and enqueues graphics acquisition on the rendering thread. Does not wait for pixels on CPU.</summary>
    public void Publish()
    {
        CheckRenderThread();
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_published) throw new InvalidOperationException("A shared texture is published only once.");
        if (!_writer.IsReleased) _writer.EndWrite();
        _texture.PublishExternalWrite();
        _published = true;
    }

    /// <summary>Retains a published texture for materials. Caller owns the returned handle independently of this compute adapter.</summary>
    /// <returns>An immutable graphics texture whose allocation survives adapter disposal.</returns>
    public ForgeTexture RetainTexture()
    {
        CheckRenderThread();
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (!_published) throw new InvalidOperationException("Publish the external write before retaining its graphics texture.");
        return _texture.Retain();
    }

    private void CheckRenderThread()
    {
        if (Environment.CurrentManagedThreadId != _renderThread) throw new InvalidOperationException("Publish and dispose external textures on their creating rendering thread.");
    }

    /// <summary>Waits for compute users, releases imported objects, closes exported OS handles and drops the native owner. Teardown may block.</summary>
    public void Dispose()
    {
        if (_disposed) return;
        CheckRenderThread();
        _disposed = true;
        try { _writer.Dispose(); }
        finally
        {
            _handles.Dispose();
            _texture.Dispose();
            if (_retainedOwner) { _nativeOwner.DangerousRelease(); _retainedOwner = false; }
            GC.SuppressFinalize(this);
        }
    }

    ~OpenClForgeTexture()
    {
        if (_disposed || _writer == null) return;
        var writer = _writer;
        var handles = _handles;
        var texture = _texture;
        var owner = _nativeOwner;
        var retained = _retainedOwner;
        _retainedOwner = false;
        // Keep the native texture pinned until CL stops using its allocation, even if SafeHandle finalizes first.
        ThreadPool.QueueUserWorkItem(_ =>
        {
            try { writer.Dispose(); } catch { }
            finally
            {
                handles.Dispose();
                if (retained) owner.DangerousRelease();
                GC.KeepAlive(texture);
            }
        });
    }
}
