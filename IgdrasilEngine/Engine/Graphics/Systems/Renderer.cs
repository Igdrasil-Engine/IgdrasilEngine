using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Components;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Runtime;
using IgdrasilEngine.Game.Components;

namespace IgdrasilEngine.Engine.Graphics.Systems;

public class Renderer : Engine.ECS.System
{
    public override void Start(Entity entity)
    {
        var renderer = entity.GetFirstComponent<RenderData>();
        TaskManager.AddRenderTask(() => renderer?.GetDrawable()?.Create());
    }

    public override void Render(Entity entity, Viewport viewport, float delta)
    {
        var renderer = entity.GetFirstComponent<RenderData>();
        if (renderer == null) return;
        var transform = entity.GetFirstComponent<Transform>();
        if (transform == null) return;
        var drawable = renderer.GetDrawable();
        if (drawable == null) return;

        viewport.Draw(drawable, new RenderState(
            transform.ToMatrix(), renderer.ZIndex, renderer.Material
        ));
    }

    public override void End(Entity entity)
    {
        var renderer = entity.GetFirstComponent<RenderData>();
        renderer?.GetDrawable()?.Dispose();
    }
}