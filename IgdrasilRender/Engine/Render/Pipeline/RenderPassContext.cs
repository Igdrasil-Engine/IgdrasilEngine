using IgdrasilEngine.Engine.Graphics.Structures;

namespace IgdrasilEngine.Engine.Render.Pipeline;

/// <summary>
/// Frame data shared with render passes.
/// </summary>
public readonly record struct RenderPassContext(Viewport Viewport, float DeltaTime);
