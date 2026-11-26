using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Render.UI.Documents;
using IgdrasilEngine.Engine.Render.UI.Layout;

namespace IgdrasilEngine.Engine.Render.UI.Rendering;

public sealed record UiDrawTextCommand(
    Element Element,
    UiRect Rect,
    string Text,
    string? FontFamily,
    float FontSize,
    FVector4 Color,
    float Opacity
) : IUiRenderCommand;
