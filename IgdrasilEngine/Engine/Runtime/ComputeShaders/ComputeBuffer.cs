using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.ComputeShaders;

public class ComputeBuffer : IDisposable
{
    private readonly CL _cl;
    private readonly nint _queue;
    private readonly nint _buffer;
    internal nint Pointer => _buffer;

    internal ComputeBuffer(CL cl, nint queue, nint buffer)
    {
        _cl = cl;
        _queue = queue;
        _buffer = buffer;
    }

    public unsafe void Write<T>(uint offset, uint size, T data) where T : unmanaged
    {
        _cl.EnqueueWriteBuffer(
            _queue, 
            _buffer, 
            true, 
            offset,
            size,
            data,
            0,
            null,
            out _
        );
    }
    
    public unsafe void Read<T>(uint offset, uint size, out T data) where T : unmanaged
    {

        _cl.EnqueueReadBuffer(
            _queue,
            _buffer,
            true,
            offset,
            size,
            out data,
            0,
            null,
            out _
        );
    }

    public void Dispose()
    {
        _cl.ReleaseMemObject(_buffer);
    }
}