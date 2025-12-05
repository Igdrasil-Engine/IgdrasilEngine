using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

public class ComputeImage<T> : IDisposable, IPointable<nint> where T : unmanaged
{
    private nint Pointer { get; }
    
    public unsafe ComputeImage(MemFlags flags, in ImageFormat format, in ImageDesc description)
    {
        Pointer = ComputeManager.Cl.CreateImage(ComputeManager.Context, 
            flags, 
            in format, 
            in description, 
            null,
            null);
        if (Pointer == IntPtr.Zero)
            throw new Exception("Compute image creation error.");
    }
    public unsafe ComputeImage(T[] data, MemFlags flags,  in ImageFormat format, in ImageDesc description)
    {
        fixed (T* ptr = data)
        {
            Pointer = ComputeManager.Cl.CreateImage(ComputeManager.Context,
                flags | MemFlags.CopyHostPtr,
                in format,
                in description,
                ptr,
                null);
        }
        if (Pointer == IntPtr.Zero)
            throw new Exception("Compute image creation error.");
    }
    public unsafe void Read(T[] buffer, nuint[] origin, nuint[] region, nuint rowSize, nuint sliceSize)
    {
        fixed (void* ptr = buffer)
        {
            var errNum = ComputeManager.Cl.EnqueueReadImage(
                ComputeManager.CommandQueue, 
                Pointer, 
                true, 
                origin, 
                region, 
                rowSize,
                sliceSize,
                ptr, 
                0, 
                (ReadOnlySpan<IntPtr>)null, 
                (Span<IntPtr>)null
            );
            if (errNum != (int) ErrorCodes.Success)
                throw new Exception("Error reading image. Code: " + (ErrorCodes)errNum);
            
        }
    }
    public unsafe void Write(T[] buffer, nuint[] origin, nuint[] region, nuint rowSize, nuint sliceSize)
    {
        fixed (void* ptr = buffer)
        {
            var errNum = ComputeManager.Cl.EnqueueWriteImage(
                ComputeManager.CommandQueue, 
                Pointer, 
                true, 
                origin,
                region,
                rowSize,
                sliceSize,
                ptr,
                0,
                (ReadOnlySpan<IntPtr>)null, 
                (Span<IntPtr>)null
            );
            if (errNum != (int) ErrorCodes.Success)
                throw new Exception("Error writing image.");
            
        }
    }
    public void CopyTo(ComputeImage<T> dst, nuint[] srcOrigin, nuint[] dstOrigin, nuint[] region)
    {
        var errNum = ComputeManager.Cl.EnqueueCopyImage(
            ComputeManager.CommandQueue, 
            Pointer, 
            dst.Pointer, 
            srcOrigin,
            dstOrigin,
            region,
            0,
            (ReadOnlySpan<IntPtr>)null, 
            (Span<IntPtr>)null
        );
        if (errNum != (int) ErrorCodes.Success)
            throw new Exception("Error copying image.");
    }

    public unsafe void GetProperty<T1>(ImageInfo info, out T1 value) where T1 : unmanaged => 
        ComputeManager.Cl.GetImageInfo(
            Pointer, 
            info, 
            (nuint)sizeof(T1),
            out value, 
            out _
        );
    public void Dispose() => ComputeManager.Cl.ReleaseMemObject(Pointer);
    IntPtr IPointable<IntPtr>.Pointer => Pointer;
}