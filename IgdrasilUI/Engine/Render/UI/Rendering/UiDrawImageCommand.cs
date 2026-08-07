using IgdrasilEngine.Engine.Render.UI.Documents;
using IgdrasilEngine.Engine.Render.UI.Layout;

namespace IgdrasilEngine.Engine.Render.UI.Rendering;

public sealed record UiDrawImageCommand(
    Element Element,
    UiRect Rect,
    string Source,
    float Opacity
) : IUiRenderCommand;
