using Silk.NET.Maths;

namespace IgdrasilEngine.Engine.Bifrost.Window;

/// <summary>
/// Contains framebuffer resize information for a render window.
/// </summary>
public sealed class WindowFramebufferResizeEventArgs(Vector2D<int> size)
{
    /// <summary>
    /// Gets the new framebuffer size.
    /// </summary>
    public Vector2D<int> Size { get; } = size;
}
