using IgdrasilEngine.Engine.Components;
using IgdrasilEngine.Engine.Components.Render;
using IgdrasilEngine.Engine.Components.UI;
using IgdrasilEngine.Engine.Core;
using IgdrasilEngine.Engine.Core.ECS;
using IgdrasilEngine.Engine.Core.Events;
using SFML.Graphics;
using SFML.System;
using SFML.Window;
using Transform = SFML.Graphics.Transform;

namespace IgdrasilEngine.Engine.Systems.UI;


public class ButtonSystem : Core.ECS.System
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

    public override void Update(Entity entity, float deltaTime)
    {
        if (!Input.GetButtonDown(Mouse.Button.Left)) return;
        var renderer = entity.GetFirstComponent<DrawableData>();
        if (renderer == null) return;
        var transform = entity.GetFirstComponent<Components.Transform>();
        if (transform == null) return;
        var button = entity.GetFirstComponent<Button>();
        if (button == null) return;

        var t = Transform.Identity;
        t.Combine(renderer.RenderStates.Transform);
        transform.Apply(ref t);
        t = t.GetInverse();
        
        var point = t.TransformPoint(new Vector2f(
            Input.GetAxis(Properties.Get<string>("MouseX")!),
            Input.GetAxis(Properties.Get<string>("MouseY")!)
        ));
        if (point.X is <= 0 or >= 1) return;
        if (point.Y is <= 0 or >= 1) return;
        button.OnClick.Invoke();
    }
}