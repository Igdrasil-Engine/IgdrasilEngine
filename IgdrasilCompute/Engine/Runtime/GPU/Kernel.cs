using System.Runtime.InteropServices;
using Silk.NET.OpenCL;

namespace Igdrasil.Engine.Runtime.GPU;

public class Kernel : IDisposable
{
    internal nint Pointer { get; }

    internal unsafe Kernel(Program program, string kernelName)
    {
        Pointer = ComputeManager.Cl.CreateKernel(program.Pointer, kernelName, null);
        if (Pointer != IntPtr.Zero) return;
        Dispose();
        throw new Exception("Failed to create kernel");
    }

    public unsafe void SetArgument<T>(uint index, T argument) where T : unmanaged
    {
        var errNum = ComputeManager.Cl.SetKernelArg(Pointer, index, (nuint)sizeof(T), argument);
        if (errNum != (int)ErrorCodes.Success)
            throw new Exception("Error setting kernel argument.");
    }
    public unsafe void SetArgument<T>(uint index, T[] argument) where T : unmanaged
    {
        fixed (T* ptr = argument)
        {
            var errNum = ComputeManager.Cl.SetKernelArg(Pointer, index, 
                (nuint)(sizeof(T) * argument.Length), ptr);
            if (errNum != (int)ErrorCodes.Success)
                throw new Exception("Error setting kernel argument.");
        }
       
    }

    public unsafe void Run(nuint[] globalSize, nuint[] localSize)
    {
        if (localSize.Length != globalSize.Length) 
            throw new Exception("Local size and global size have different dimensions!");
        
        var errNum = ComputeManager.Cl.EnqueueNdrangeKernel(
            ComputeManager.CommandQueue, 
            Pointer, 
            (uint) localSize.Length, 
            (nuint*) null, 
            globalSize, 
            localSize, 
            0, 
            (nint*) null, 
            (nint*) null
        );
        
        if (errNum != (int) ErrorCodes.Success)
            throw new Exception("Error queuing kernel for execution.");
    }

    public void Dispose() => ComputeManager.Cl.ReleaseContext(Pointer);
}