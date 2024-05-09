using IgdrasilEngine.Engine.Components.Render;
using IgdrasilEngine.Engine.ECS;
using SFML.Graphics;

namespace IgdrasilEngine.Engine.Systems;

public class Renderer : ECS.System
{
    public override void Render(Entity entity, RenderTarget target)
    {
        var renderer = entity.GetFirstComponent<DrawableData>();
        if (renderer == null) return;
        var transform = entity.GetFirstComponent<Components.Transform>();
        if (transform == null) return;
        var drawable = renderer.GetDrawable();
        if (drawable == null) return;

        var states = new RenderStates(renderer.RenderStates);
        transform.Apply(ref states.Transform);
        target.Draw(drawable, states);
    }
}