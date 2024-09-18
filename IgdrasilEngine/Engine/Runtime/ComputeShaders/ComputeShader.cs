using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.ComputeShaders;

public class ComputeShader : IDisposable
{
    private readonly CL _cl;
    private readonly nint _program;

    internal ComputeShader(CL cl, IntPtr program)
    {
        _cl = cl;
        _program = program;
    }

    public ShaderKernel CreateKernel(string kernelName)
    {
        var kernel = _cl.CreateKernel(_program, kernelName, out _);
        return new ShaderKernel(_cl, kernel);
    }

    public void Dispose()
    {
        _cl.ReleaseProgram(_program);
    }
}