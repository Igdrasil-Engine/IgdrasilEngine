using IgdrasilEngine.Engine.Bifrost.Core;

namespace IgdrasilEngine.Engine.Bifrost.Core.Render;

/// <summary>
/// Provides a thin frame boundary coordinator over <see cref="IRenderPresentationContext"/>.
/// </summary>
public sealed class RenderPresentationFrameCoordinator : IRenderPresentationFrameCoordinator
{
    private ulong _sequence;

    /// <summary>
    /// Raised when a frame was successfully acquired.
    /// </summary>
    public event Action<RenderPresentationFrame>? OnFrameStarted;

    /// <summary>
    /// Raised when a frame was successfully presented.
    /// </summary>
    public event Action<RenderPresentationFrame>? OnFramePresented;

    /// <summary>
    /// Raised when frame acquisition or presentation failed and the caller should retry later.
    /// </summary>
    public event Action<IRenderPresentationContext>? OnFrameDeferred;

    public bool TryBeginFrame(IRenderPresentationContext context, out RenderPresentationFrame frame)
    {
        ArgumentNullException.ThrowIfNull(context);

        frame = default;
        if (!context.TryAcquireNextImage(out var imageIndex))
        {
            OnFrameDeferred?.Invoke(context);
            return false;
        }

        frame = new RenderPresentationFrame(context, ++_sequence, imageIndex);
        OnFrameStarted?.Invoke(frame);
        return true;
    }

    public bool TryPresentFrame(RenderPresentationFrame frame)
    {
        if (!frame.PresentationContext.TryPresent(frame.ImageIndex))
        {
            OnFrameDeferred?.Invoke(frame.PresentationContext);
            return false;
        }

        OnFramePresented?.Invoke(frame);
        return true;
    }

    public void Invalidate(IRenderPresentationContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.Invalidate();
    }
}
