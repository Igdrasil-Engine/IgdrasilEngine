namespace IgdrasilEngine.Engine.Bifrost.Core.RenderPaths;

/// <summary>
/// Describes whether a render path is intended for presentation-backed rendering, headless rendering, or both.
/// </summary>
public enum RenderPathExecutionMode
{
    /// <summary>
    /// The render path can be used in any execution mode.
    /// </summary>
    Any,

    /// <summary>
    /// The render path must support presenting to a window surface.
    /// </summary>
    Presentation,

    /// <summary>
    /// The render path must support headless execution without a presentation surface.
    /// </summary>
    Headless
}
