using IgdrasilEngine.Engine.Utils.Structures;
using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

public class ScalableMemoryObject<T> : IDisposable, IPointable<nint> where T : unmanaged
{
    public ScalableArray<T> Data { get; }
    private nint _pointer;

    public ScalableMemoryObject(ScalableArray<T> array, MemFlags flags)
    {
        Data = array;
        Data.OnResize += () => Resize(flags | MemFlags.CopyHostPtr);
        Resize(flags | MemFlags.CopyHostPtr);
    }
    public ScalableMemoryObject(int startBatch, MemFlags flags, float scalingFactor = 2)
    {
        Data = new ScalableArray<T>(startBatch, scalingFactor);
        Data.OnResize += () => Resize(flags | MemFlags.CopyHostPtr);
        Resize(flags | MemFlags.CopyHostPtr);
    }

    private unsafe void Resize(MemFlags flags)
    {
        if (_pointer != IntPtr.Zero)
        {
            ComputeManager.Cl.Finish(ComputeManager.CommandQueue);
            ComputeManager.Cl.ReleaseMemObject(_pointer);
        }
        fixed (void* ptr = Data.Buffer)
        {
            _pointer = ComputeManager.Cl.CreateBuffer(
                ComputeManager.Context,
                flags,
                (nuint)(sizeof(T) * Data.Buffer.Length),
                ptr,
                null
            );
        }
        if (_pointer == IntPtr.Zero)
            throw new Exception("Error creating memory object.");
    }
    public unsafe void Read(uint offset, uint size)
    {
        fixed (void* ptr = Data.Buffer)
        {
            var code = ComputeManager.Cl.EnqueueReadBuffer(
                ComputeManager.CommandQueue, 
                _pointer, 
                true, 
                (nuint)(offset * sizeof(T)), 
                (nuint)(size * sizeof(T)), 
                ptr, 
                0, 
                null, 
                null
            );
            if (code != (int) ErrorCodes.Success)
                throw new Exception("Error reading buffer. Code: " + (ErrorCodes)code);
            
        }
    }
    public void Read() => Read(0, (uint)Data.Buffer.Length);
    
    public unsafe void Write(uint offset, uint size)
    {
        fixed (void* ptr = Data.Buffer)
        {
            var code = ComputeManager.Cl.EnqueueWriteBuffer(
                ComputeManager.CommandQueue, 
                _pointer, 
                true, 
                (nuint)(offset * sizeof(T)), 
                (nuint)(size * sizeof(T)), 
                ptr, 
                0, 
                null, 
                null
            );
            if (code != (int) ErrorCodes.Success)
                throw new Exception("Error writing buffer. Code: " + (ErrorCodes)code);
        }
    }
    public void Write() => Write(0, (uint)Data.Buffer.Length);
    public unsafe void GetProperty<T1>(MemInfo info, out T1 value) where T1 : unmanaged
    {
        var code = ComputeManager.Cl.GetMemObjectInfo(
            _pointer,
            info,
            (nuint)sizeof(T1),
            out value,
            out _
        );
        if (code != (int) ErrorCodes.Success)
            throw new Exception("Error getting memory object info. Code: " + code);
    }

    public void Dispose() => ComputeManager.Cl.ReleaseMemObject(_pointer);
    IntPtr IPointable<IntPtr>.Pointer => _pointer;
}