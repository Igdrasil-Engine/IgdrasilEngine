using IgdrasilEngine.Engine.Bifrost.Window;

namespace IgdrasilEngine.Engine.Bifrost.Core;

/// <summary>
/// Represents a window-bound presentation context that owns swapchain-like resources for the active backend.
/// </summary>
public interface IRenderPresentationContext : IDisposable
{
    /// <summary>
    /// Gets the window associated with this presentation context.
    /// </summary>
    public RenderWindow Window { get; }

    /// <summary>
    /// Marks the presentation resources as invalid so they can be recreated on the next frame.
    /// </summary>
    public void Invalidate();

    /// <summary>
    /// Tries to acquire the next presentable image from the backend.
    /// </summary>
    /// <param name="imageIndex">The acquired backend image index.</param>
    /// <returns><see langword="true"/> if an image was acquired; otherwise, <see langword="false"/>.</returns>
    public bool TryAcquireNextImage(out uint imageIndex);

    /// <summary>
    /// Tries to present a previously acquired image to the associated window.
    /// </summary>
    /// <param name="imageIndex">The backend image index to present.</param>
    /// <returns><see langword="true"/> if presentation succeeded; otherwise, <see langword="false"/>.</returns>
    public bool TryPresent(uint imageIndex);
}
