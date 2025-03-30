using IgdrasilEngine.Engine.Utils.Structures;
using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

public class ScalableMemoryObject<T> : IDisposable, IPointable<nint> where T : unmanaged
{
    public ScalableArray<T> Data { get; }
    public nint Pointer { get; private set; }

    public ScalableMemoryObject(ScalableArray<T> array, MemFlags flags)
    {
        Data = array;
        Data.OnResize += () => Resize(flags);
        Resize(flags);
    }
    public ScalableMemoryObject(int startBatch, MemFlags flags, float scalingFactor = 2)
    {
        Data = new ScalableArray<T>(startBatch, scalingFactor);
        Data.OnResize += () => Resize(flags);
        Resize(flags);
    }

    private unsafe void Resize(MemFlags flags)
    {
        if (Pointer != IntPtr.Zero)
            ComputeManager.Cl.ReleaseMemObject(Pointer);
        fixed (void* ptr = Data.Buffer)
        {
            Pointer = ComputeManager.Cl.CreateBuffer(
                ComputeManager.Context,
                flags,
                (nuint)(sizeof(T) * Data.Buffer.Length),
                ptr,
                null
            );
        }
        if (Pointer == IntPtr.Zero)
            throw new Exception("Error creating memory object.");
    }
    public unsafe void Read(uint offset, uint size)
    {
        fixed (void* ptr = Data.Buffer)
        {
            var errNum = ComputeManager.Cl.EnqueueReadBuffer(
                ComputeManager.CommandQueue, 
                Pointer, 
                true, 
                (nuint)(offset * sizeof(T)), 
                (nuint)(size * sizeof(T)), 
                ptr, 
                0, 
                null, 
                null
            );
            if (errNum != (int) ErrorCodes.Success)
                throw new Exception("Error reading buffer.");
            
        }
    }
    public void Read() => Read(0, (uint)Data.Buffer.Length);
    
    public unsafe void Write(uint offset, uint size)
    {
        fixed (void* ptr = Data.Buffer)
        {
            var errNum = ComputeManager.Cl.EnqueueWriteBuffer(
                ComputeManager.CommandQueue, 
                Pointer, 
                true, 
                (nuint)(offset * sizeof(T)), 
                (nuint)(size * sizeof(T)), 
                ptr, 
                0, 
                null, 
                null
            );
            if (errNum != (int) ErrorCodes.Success)
                throw new Exception("Error writing buffer.");
            
        }
    }
    public void Write() => Write(0, (uint)Data.Buffer.Length);
    public unsafe void GetProperty<T1>(MemInfo info, out T1 value) where T1 : unmanaged => 
        ComputeManager.Cl.GetMemObjectInfo(
            Pointer, 
            info, 
            (nuint)sizeof(T1),
            out value, 
            out _
        );

    public void Dispose() => ComputeManager.Cl.ReleaseMemObject(Pointer);
    IntPtr IPointable<IntPtr>.GetPointer() => Pointer;
}