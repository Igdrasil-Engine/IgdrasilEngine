using Microsoft.Win32.SafeHandles;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Owned OS opaque handles (Win32 NT handles or Linux FDs); keep alive until imported compute objects have been released.</summary>
public sealed class ForgeExternalTextureHandles : IDisposable
{
    /// <summary>Dedicated Vulkan image allocation handle.</summary>
    public SafeFileHandle Memory { get; }
    /// <summary>Vulkan signals this binary semaphore before compute acquisition.</summary>
    public SafeFileHandle ToCompute { get; }
    /// <summary>Compute must signal this binary semaphore before graphics publication.</summary>
    public SafeFileHandle ToGraphics { get; }
    /// <summary>Image width.</summary>
    public uint Width { get; }
    /// <summary>Image height.</summary>
    public uint Height { get; }

    internal ForgeExternalTextureHandles(nint memory, nint toCompute, nint toGraphics, uint width, uint height)
    {
        Memory = new SafeFileHandle(memory, ownsHandle: true);
        ToCompute = new SafeFileHandle(toCompute, ownsHandle: true);
        ToGraphics = new SafeFileHandle(toGraphics, ownsHandle: true);
        Width = width;
        Height = height;
    }

    /// <summary>Closes the exported OS handles, not the Vulkan texture itself.</summary>
    public void Dispose()
    {
        ToGraphics.Dispose();
        ToCompute.Dispose();
        Memory.Dispose();
    }
}
