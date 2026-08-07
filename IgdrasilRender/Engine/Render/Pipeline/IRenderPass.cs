namespace IgdrasilEngine.Engine.Render.Pipeline;

/// <summary>
/// Optional render stage that can draw into the currently bound render target.
/// </summary>
public interface IRenderPass
{
    /// <summary>
    /// Whether the pass should be executed.
    /// </summary>
    bool IsEnabled { get; }

    /// <summary>
    /// Order inside the render pipeline. Lower values are rendered first.
    /// </summary>
    int RenderOrder { get; }

    /// <summary>
    /// Draws the pass into the currently bound target.
    /// </summary>
    void Render(RenderPassContext context);
}
