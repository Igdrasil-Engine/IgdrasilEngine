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

    public void SetArgument<T>(uint index, T value) where T : unmanaged
    {
        // TODO: Error CS9058 - WTF???
        // _cl.SetKernelArg(_kernel, index, (nuint)Unsafe.SizeOf<T>(), value);
    }
    public void SetArgument(uint index, ComputeBuffer buffer)
    {
        // TODO: Error CS9058 - WTF???
        // _cl.SetKernelArg(_kernel, index, (nuint)Unsafe.SizeOf<nint>(), buffer.Pointer);
    }

    public void Dispose()
    {
        _cl.ReleaseKernel(_kernel);
    }
}