using IgdrasilEngine.Engine.Bifrost.Core;

namespace IgdrasilEngine.Engine.Bifrost.Core.Render;

/// <summary>
/// Coordinates presentation frame boundaries without owning render commands.
/// </summary>
public interface IRenderPresentationFrameCoordinator
{
    /// <summary>
    /// Tries to begin a presentation frame by acquiring the next backend image.
    /// </summary>
    /// <param name="context">The presentation context that should provide a frame image.</param>
    /// <param name="frame">The acquired frame metadata.</param>
    /// <returns><see langword="true"/> if a frame was acquired; otherwise, <see langword="false"/>.</returns>
    bool TryBeginFrame(IRenderPresentationContext context, out RenderPresentationFrame frame);

    /// <summary>
    /// Tries to present a previously acquired frame.
    /// </summary>
    /// <param name="frame">The frame that should be presented.</param>
    /// <returns><see langword="true"/> if presentation succeeded; otherwise, <see langword="false"/>.</returns>
    bool TryPresentFrame(RenderPresentationFrame frame);

    /// <summary>
    /// Invalidates the specified presentation context.
    /// </summary>
    /// <param name="context">The presentation context to invalidate.</param>
    void Invalidate(IRenderPresentationContext context);
}
