using IgdrasilEngine.Engine.Components.Render;
using IgdrasilEngine.Engine.Components.UI;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Events;
using SFML.System;
using SFML.Window;
using Transform = SFML.Graphics.Transform;

namespace IgdrasilEngine.Engine.Systems.UI;


public class ButtonController : ECS.System
{
    public override void Update(Entity entity, float deltaTime)
    {
        if (!Input.GetButtonDown(Mouse.Button.Left)) return;
        var button = entity.GetFirstComponent<Button>();
        if (button == null) return;
        var drawable = entity.GetFirstComponent<DrawableData>();
        if (drawable == null) return;
        var transform = entity.GetFirstComponent<Components.Transform>();
        if (transform == null) return;

        var t = Transform.Identity;
        t.Combine(drawable.RenderStates.Transform);
        transform.Apply(ref t);
        t = t.GetInverse();
        
        var point = t.TransformPoint(new Vector2f(
            Input.GetAxis(Properties.Get<string>("ScreenX")!),
            Input.GetAxis(Properties.Get<string>("ScreenY")!)
        ));
        
        var size = drawable.GetDrawableSize();
        if (point.X <= 0 || point.X >= size.X) return;
        if (point.Y <= 0 || point.Y >= size.Y) return;
        button.OnClick.Invoke();
    }
}