using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

public class Kernel : IDisposable, IPointable<nint>
{
    private nint Pointer { get; }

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
            throw new Exception("Error setting kernel argument. Code: " + (ErrorCodes)errNum);
    }
    public unsafe void SetArgument<T>(uint index, T[] argument) where T : unmanaged
    {
        fixed (T* ptr = argument)
        {
            var errNum = ComputeManager.Cl.SetKernelArg(Pointer, index, 
                (nuint)(sizeof(T) * argument.Length), ptr);
            if (errNum != (int)ErrorCodes.Success)
                throw new Exception("Error setting kernel argument. Code: " + (ErrorCodes)errNum);
        }
    }
    public unsafe void SetArgument(uint index, IPointable<nint> objects)
    {
        var errNum = ComputeManager.Cl.SetKernelArg(Pointer, index, (nuint)sizeof(nint), objects.Pointer);
        if (errNum != (int)ErrorCodes.Success)
            throw new Exception("Error setting kernel argument. Code: " + (ErrorCodes)errNum);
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
            throw new Exception("Error queuing kernel for execution. Code: " + (ErrorCodes)errNum);
    }

    public void Dispose() => ComputeManager.Cl.ReleaseContext(Pointer);
    IntPtr IPointable<IntPtr>.Pointer => Pointer;

    public void Wait()
    {
        if (ComputeManager.CommandQueue != IntPtr.Zero)
        {
            var errNum = ComputeManager.Cl.Finish(ComputeManager.CommandQueue); 
            if (errNum != (int) ErrorCodes.Success)
                throw new Exception("Error finishing kernels. Code: " + (ErrorCodes)errNum);
        }
        else throw new Exception("CommandQueue is null or invalid");
    }
}