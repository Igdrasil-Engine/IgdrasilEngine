using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Physics.Components;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Runtime;
using IgdrasilEngine.Engine.Runtime.Task;

namespace IgdrasilEngine.Engine.Render.Systems;

public class Renderer : Engine.ECS.System
{
    public override void OnStart(Entity entity)
    {
        var renderers = entity.GetComponents<RenderData>();
        if (renderers == null) return;
        TaskManager.AddRenderTask(() =>
        {
            foreach (var renderer in renderers)
                renderer.GetDrawable()?.Create();
        });
    }

    public override void OnRender(Entity entity, RenderData data, Viewport viewport, float delta)
    {
        var transform = entity.GetFirstComponent<Transform>();
        if (transform == null) return;
        var drawable = data.GetDrawable();
        if (drawable == null) return;

        viewport.Draw(drawable, new RenderState(
            transform.ToMatrix(), data.ZIndex, data.Material
        ));
        transform.BoundaryBox = data.GetDrawableSize();
    }

    public override void OnEnd(Entity entity)
    {
        var renderers = entity.GetComponents<RenderData>();
        if (renderers == null) return;
        TaskManager.AddRenderTask(() =>
        {
            foreach (var renderer in renderers)
                renderer.GetDrawable()?.Dispose();
        });
    }
}