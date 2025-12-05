using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

public class MemoryObject<T> : IDisposable, IPointable<nint> where T : unmanaged
{
    private nint Pointer { get; }

    public unsafe MemoryObject(T[] buffer, MemFlags flags)
    {
        fixed (void* ptr = buffer)
        {
            Pointer = ComputeManager.Cl.CreateBuffer(
                ComputeManager.Context,
                flags | MemFlags.CopyHostPtr,
                (nuint)(sizeof(T) * buffer.Length),
                ptr,
                null
            );
        }
        if (Pointer == IntPtr.Zero)
            throw new Exception("Error creating memory object.");
        
    }
    public unsafe MemoryObject(uint size, MemFlags flags)
    {
        Pointer = ComputeManager.Cl.CreateBuffer(
            ComputeManager.Context,
            flags,
            (nuint)(sizeof(T) * size),
            null,
            null
        );
        if (Pointer == IntPtr.Zero)
            throw new Exception("Error creating memory object.");
    }

    public unsafe void Read(uint offset, T[] buffer)
    {
        fixed (void* ptr = buffer)
        {
            var errNum = ComputeManager.Cl.EnqueueReadBuffer(
                ComputeManager.CommandQueue, 
                Pointer, 
                true, 
                (nuint)(offset * sizeof(T)), 
                (nuint)(buffer.Length * sizeof(T)), 
                ptr, 
                0, 
                null, 
                null
            );
            if (errNum != (int) ErrorCodes.Success)
                throw new Exception("Error reading buffer. Code: " + (ErrorCodes)errNum);
            
        }
    }
    public unsafe void Write(uint offset, T[] buffer)
    {
        fixed (void* ptr = buffer)
        {
            var errNum = ComputeManager.Cl.EnqueueWriteBuffer(
                ComputeManager.CommandQueue, 
                Pointer, 
                true, 
                (nuint)(offset * sizeof(T)), 
                (nuint)(buffer.Length * sizeof(T)), 
                ptr, 
                0, 
                null, 
                null
            );
            if (errNum != (int) ErrorCodes.Success)
                throw new Exception("Error writing buffer. Code: " + (ErrorCodes)errNum);
            
        }
    }
    public unsafe void GetProperty<T1>(MemInfo info, out T1 value) where T1 : unmanaged => 
        ComputeManager.Cl.GetMemObjectInfo(
            Pointer, 
            info, 
            (nuint)sizeof(T1),
            out value, 
            out _
        );

    public void Dispose() => ComputeManager.Cl.ReleaseMemObject(Pointer);
    IntPtr IPointable<IntPtr>.Pointer => Pointer;
}