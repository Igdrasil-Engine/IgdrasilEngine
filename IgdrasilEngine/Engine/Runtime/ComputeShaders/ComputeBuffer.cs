using System.Runtime.CompilerServices;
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

    public void Write<T>(uint offset, uint size, ReadOnlySpan<T> data) where T : unmanaged
    {
        var s = (uint) Unsafe.SizeOf<T>();
        _cl.EnqueueWriteBuffer(
            _queue, 
            _buffer, 
            true, 
            offset * s,
            size * s,
            data,
            0,
            ReadOnlySpan<IntPtr>.Empty,
            Span<IntPtr>.Empty
        );
    }
    public void Write<T>(ReadOnlySpan<T> data) where T : unmanaged
    {
        _cl.EnqueueWriteBuffer(
            _queue, 
            _buffer, 
            true, 
            0,
            (uint) (data.Length * Unsafe.SizeOf<T>()),
            data,
            0,
            ReadOnlySpan<IntPtr>.Empty,
            Span<IntPtr>.Empty
        );
    }
    
    public void Read<T>(uint offset, uint size, Span<T> data) where T : unmanaged
    {
        var s = (uint) Unsafe.SizeOf<T>();
        _cl.EnqueueReadBuffer(
            _queue,
            _buffer,
            true,
            offset * s,
            size * s,
            data,
            0,
            ReadOnlySpan<IntPtr>.Empty,
            Span<IntPtr>.Empty
        );
    }
    public void Read<T>(Span<T> data) where T : unmanaged
    {
        _cl.EnqueueReadBuffer(
            _queue,
            _buffer,
            true,
            0,
            (uint) (data.Length * Unsafe.SizeOf<T>()),
            data,
            0,
            ReadOnlySpan<IntPtr>.Empty,
            Span<IntPtr>.Empty
        );
    }

    public void Dispose()
    {
        _cl.ReleaseMemObject(_buffer);
    }
}