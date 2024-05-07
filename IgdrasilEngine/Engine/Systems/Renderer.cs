using IgdrasilEngine.Engine.Components.Render;
using IgdrasilEngine.Engine.Core.ECS;
using SFML.Graphics;

namespace IgdrasilEngine.Engine.Systems;

public class Renderer : Core.ECS.System
{
    public override void Render(Entity entity, RenderTarget target)
    {
        var renderer = entity.GetFirstComponent<DrawableData>();
        if (renderer == null) return;
        var transform = entity.GetFirstComponent<Components.Transform>();
        if (transform == null) return;

        var states = new RenderStates(renderer.RenderStates);
        transform.Apply(ref states.Transform);
        target.Draw(renderer.Drawable, states);
    }
}