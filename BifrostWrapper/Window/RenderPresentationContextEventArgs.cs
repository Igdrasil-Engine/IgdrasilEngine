using IgdrasilEngine.Engine.Bifrost.Core;

namespace IgdrasilEngine.Engine.Bifrost.Window;

/// <summary>
/// Contains presentation context lifecycle information.
/// </summary>
public sealed class RenderPresentationContextEventArgs(
    RenderWindow window,
    IRenderPresentationContext context)
{
    /// <summary>
    /// Gets the window associated with the presentation context.
    /// </summary>
    public RenderWindow Window { get; } = window;

    /// <summary>
    /// Gets the presentation context involved in the lifecycle transition.
    /// </summary>
    public IRenderPresentationContext Context { get; } = context;
}
