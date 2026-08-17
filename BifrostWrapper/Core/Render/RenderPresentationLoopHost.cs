using IgdrasilEngine.Engine.Bifrost.Window;

namespace IgdrasilEngine.Engine.Bifrost.Core.Render;

/// <summary>
/// Orchestrates a backend-agnostic presentation loop without implementing rendering.
/// </summary>
public sealed class RenderPresentationLoopHost(IRenderPresentationFrameCoordinator frameCoordinator)
{
    /// <summary>
    /// Raised after a frame was acquired and before rendering should begin.
    /// </summary>
    public event Action<RenderPresentationFrame>? OnFrameReadyForRender;

    /// <summary>
    /// Tries to process a single presentation frame for the specified window.
    /// </summary>
    /// <param name="window">The window whose presentation context should be processed.</param>
    /// <param name="renderFrame">Callback that should perform backend-specific rendering work for the frame.</param>
    /// <returns><see langword="true"/> if the frame was acquired and presented; otherwise, <see langword="false"/>.</returns>
    public bool TryProcessFrame(RenderWindow window, Action<RenderPresentationFrame> renderFrame)
    {
        ArgumentNullException.ThrowIfNull(window);
        ArgumentNullException.ThrowIfNull(renderFrame);

        var context = window.PresentationContext;
        if (context == null)
            return false;

        if (!frameCoordinator.TryBeginFrame(context, out var frame))
            return false;

        OnFrameReadyForRender?.Invoke(frame);

        // TODO: Build a backend-specific render bridge here.
        // The callback should record/submit render work for the acquired frame before presentation.
        renderFrame(frame);

        return frameCoordinator.TryPresentFrame(frame);
    }

    /// <summary>
    /// Invalidates the current presentation resources for the specified window.
    /// </summary>
    /// <param name="window">The window whose presentation context should be invalidated.</param>
    public void Invalidate(RenderWindow window)
    {
        ArgumentNullException.ThrowIfNull(window);
        if (window.PresentationContext != null)
            frameCoordinator.Invalidate(window.PresentationContext);
    }
}
