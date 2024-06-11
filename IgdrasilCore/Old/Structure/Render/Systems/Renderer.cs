using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.StateProcessors;
using IgdrasilEngine.Engine.Render.Components;
using Transform = IgdrasilEngine.Engine.Objects.Components.Transform;

namespace IgdrasilEngine.Engine.Render.Systems;

public class Renderer : ECS.System
{
    public override void Start(Entity entity)
    {
        var renderer = entity.GetFirstComponent<DrawableData>();
        renderer?.Material?.Start();
    }

    public override void Render(Entity entity, RenderContext context)
    {
        var renderer = entity.GetFirstComponent<DrawableData>();
        if (renderer == null) return;
        var transform = entity.GetFirstComponent<Transform>();
        if (transform == null) return;
        var drawable = renderer.GetDrawable();
        if (drawable == null) return;

        context.Draw(drawable, new RenderState(
            renderer.Material,
            transform.ToMatrix(),
            renderer.ZIndex,
            renderer.BaseBlend,
            renderer.DrawableBlend
        ));
    }
}