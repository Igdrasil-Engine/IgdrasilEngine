using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Render.Components;
using SFML.Graphics;
using Transform = IgdrasilEngine.Engine.Objects.Components.Transform;

namespace IgdrasilEngine.Engine.Render.Systems;

public class Renderer : ECS.System
{
    public override void Render(Entity entity, RenderContext context)
    {
        var renderer = entity.GetFirstComponent<DrawableData>();
        if (renderer == null) return;
        var transform = entity.GetFirstComponent<Transform>();
        if (transform == null) return;
        var drawable = renderer.GetDrawable();
        if (drawable == null) return;

        var states = new RenderStates(renderer.RenderStates);
        transform.Apply(ref states.Transform);
        
        renderer.Material?.Apply();
        drawable.Draw(context, states);
        renderer.Material?.Reset();
    }
}