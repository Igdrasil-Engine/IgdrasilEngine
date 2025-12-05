using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

public class Program : IDisposable, IPointable<nint>
{
    internal nint Pointer { get; }

    public unsafe Program(string code) : this([code]) { }
    public unsafe Program(string[] code)
    {
        Pointer = ComputeManager.Cl.CreateProgramWithSource(ComputeManager.Context, (uint)code.Length, code, null, null);
        if (Pointer == IntPtr.Zero)
            throw new Exception("Failed to create ComputeManager.Cl program from source.");

        var errNum = ComputeManager.Cl.BuildProgram(Pointer, 0, null, (byte*) null, null, null);
        
        if (errNum == (int)ErrorCodes.Success) return;
        _ = ComputeManager.Cl.GetProgramBuildInfo(Pointer,  ComputeManager.Device, ProgramBuildInfo.BuildLog, 0, null, out var buildLogSize);
        var log = new byte[buildLogSize / sizeof(byte)];
        fixed (void* pValue = log)
            ComputeManager.Cl.GetProgramBuildInfo(Pointer, ComputeManager.Device, ProgramBuildInfo.BuildLog, buildLogSize, pValue, null);
        
        var build_log = System.Text.Encoding.UTF8.GetString(log);
        Dispose();
        throw new Exception(
            $"""
             Failed to build program:
             =============== OpenComputeManager.Cl Program Build Info ================
             {build_log}
             ==========================================================
             """);
    }

    public Kernel CreateKernel(string kernelName) => new(this, kernelName);
    public void Dispose() => ComputeManager.Cl.ReleaseProgram(Pointer);
    IntPtr IPointable<IntPtr>.Pointer => Pointer;
}