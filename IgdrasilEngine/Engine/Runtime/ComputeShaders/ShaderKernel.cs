using System.Runtime.CompilerServices;
using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.ComputeShaders;

public class ShaderKernel : IDisposable
{
    private readonly CL _cl;
    private nint _kernel;
    internal nint Pointer => _kernel;

    internal ShaderKernel(CL cl, IntPtr kernel)
    {
        _cl = cl;
        _kernel = kernel;
    }

    public void SetArgument<T>(uint index, in T value) where T : unmanaged
    {
        _cl.SetKernelArg(_kernel, index, (nuint)Unsafe.SizeOf<T>(), in value);
    }
    public void SetArgument(uint index, ComputeBuffer buffer)
    {
        _cl.SetKernelArg(_kernel, index, (nuint)Unsafe.SizeOf<nint>(), buffer.Pointer);
    }

    public void Dispose()
    {
        _cl.ReleaseKernel(_kernel);
    }
}