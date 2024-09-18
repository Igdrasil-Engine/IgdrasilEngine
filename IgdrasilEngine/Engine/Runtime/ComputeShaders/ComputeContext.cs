using System.Runtime.CompilerServices;
using Silk.NET.OpenCL;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Runtime.ComputeShaders;

public class ComputeContext : IDisposable
{
    private readonly CL _cl;
    private readonly nint _device;
    private readonly nint _context;
    private readonly nint _queue;

    internal ComputeContext(CL cl, nint device, nint context, CommandQueueProperties properties)
    {
        _cl = cl;
        _device = device;
        _context = context;
        _queue = _cl.CreateCommandQueue(_context, device, properties, out _);
    }

    public ComputeBuffer CreateBuffer<T>(MemFlags memFlags, uint size, Span<T> host) where T : unmanaged
    {
        var buffer = _cl.CreateBuffer(
            _context,
            memFlags,
            size * (uint) Unsafe.SizeOf<T>(),
            host,
            Span<int>.Empty
        );
        return new ComputeBuffer(_cl, _queue, buffer);
    }
    public ComputeBuffer CreateBuffer<T>(MemFlags memFlags, Span<T> host) where T : unmanaged
    {
        var buffer = _cl.CreateBuffer(
            _context,
            memFlags,
            (uint) (host.Length * Unsafe.SizeOf<T>()),
            host,
            Span<int>.Empty
        );
        return new ComputeBuffer(_cl, _queue, buffer);
    }

    public unsafe ComputeShader LoadShader(string code)
    {
        fixed (UIntPtr* lengths = new[] { (nuint)code.Length })
        fixed (IntPtr* devices = new[] { _device })
        {
            var program = _cl.CreateProgramWithSource(
                _context,
                1,
                new[] { code },
                lengths,
                out _
            );
            _cl.BuildProgram(
                program,
                1,
                devices,
                string.Empty,
                null,
                null
            );
            return new ComputeShader(_cl, program);
        }
    }

    public unsafe void ExecuteKernel(ShaderKernel kernel, uint[] globalSize, uint[] localSize)
    {
        if (globalSize.Length != localSize.Length) 
            throw new ArgumentException("Global size and local size must be the same.");
        fixed (UIntPtr* globalWorkSize = globalSize.Select(i => (nuint)i).ToArray())
        fixed (UIntPtr* localWorkSize = localSize.Select(i => (nuint)i).ToArray())
                _cl.EnqueueNdrangeKernel(
                    _queue,
                    kernel.Pointer,
                    (uint)globalSize.Length,
                    null,
                    globalWorkSize,
                    localWorkSize,
                    0,
                    null,
                    out _
                );
    }

    public void Finish()
    {
        _cl.Finish(_queue);
    }

    public void Dispose()
    {
        _cl.ReleaseCommandQueue(_queue);
        _cl.ReleaseContext(_context);
        _cl.ReleaseDevice(_device);
    }
}