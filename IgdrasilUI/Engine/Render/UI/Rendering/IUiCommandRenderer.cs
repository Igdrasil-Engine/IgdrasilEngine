using IgdrasilEngine.Engine.Render.Pipeline;
using IgdrasilEngine.Engine.Render.UI.Components;

namespace IgdrasilEngine.Engine.Render.UI.Rendering;

public interface IUiCommandRenderer
{
    void Render(IReadOnlyList<IUiRenderCommand> commands, RenderPassContext context, UiRenderComponent component);
}
