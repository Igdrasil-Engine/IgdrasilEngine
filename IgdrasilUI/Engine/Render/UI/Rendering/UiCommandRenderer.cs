using IgdrasilEngine.Engine.Render.Pipeline;
using IgdrasilEngine.Engine.Render.UI.Components;

namespace IgdrasilEngine.Engine.Render.UI.Rendering;

public static class UiCommandRenderer
{
    public static IUiCommandRenderer Null { get; } = new NullUiCommandRenderer();
    public static IUiCommandRenderer Immediate { get; } = new UiImmediateCommandRenderer();

    private sealed class NullUiCommandRenderer : IUiCommandRenderer
    {
        public void Render(IReadOnlyList<IUiRenderCommand> commands, RenderPassContext context, UiRenderComponent component)
        {
        }
    }
}
