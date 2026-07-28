using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Render.UI.Documents;
using IgdrasilEngine.Engine.Render.UI.Layout;

namespace IgdrasilEngine.Engine.Render.UI.Rendering;

public sealed record UiDrawRectCommand(
    Element Element,
    UiRect Rect,
    FVector4 Color,
    float Opacity
) : IUiRenderCommand;
