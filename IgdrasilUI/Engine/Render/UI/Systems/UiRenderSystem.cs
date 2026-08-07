using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Render.Pipeline;
using IgdrasilEngine.Engine.Render.UI.Components;

namespace IgdrasilEngine.Engine.Render.UI.Systems;

public class UiRenderSystem : IgdrasilEngine.Engine.ECS.System
{
    public override void OnStart(Entity entity)
    {
        var document = entity.GetComponent<UiDocumentComponent>();
        var render = entity.GetComponent<UiRenderComponent>();
        if (document == null || render == null) return;

        RenderPipeline.Register(render.EnsurePass(document));
    }

    public override void OnEnd(Entity entity)
    {
        var render = entity.GetComponent<UiRenderComponent>();
        if (render?.Pass == null) return;

        RenderPipeline.Unregister(render.Pass);
    }
}
