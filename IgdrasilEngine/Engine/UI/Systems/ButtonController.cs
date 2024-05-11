using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Events;
using IgdrasilEngine.Engine.Objects.Components;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.UI.Components;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace IgdrasilEngine.Engine.UI.Systems;


public class ButtonController : ECS.System
{
    public override void Update(Entity entity, float deltaTime)
    {
        if (!Input.GetButtonDown(MouseButton.Left)) return;
        var button = entity.GetFirstComponent<Button>();
        if (button == null) return;
        var drawable = entity.GetFirstComponent<DrawableData>();
        if (drawable == null) return;
        var transform = entity.GetFirstComponent<Objects.Components.Transform>();
        if (transform == null) return;

        var t = Transform.Identity;
        t.Combine(drawable.RenderStates.Transform);
        transform.Apply(ref t);
        t = t.GetInverse();
        
        var point = t.TransformPoint(new Vector2(
            Input.GetAxis(Properties.Get<string>("ScreenX")!),
            Input.GetAxis(Properties.Get<string>("ScreenY")!)
        ));
        
        var size = drawable.GetDrawableSize();
        if (point.X <= 0 || point.X >= size.Width) return;
        if (point.Y <= 0 || point.Y >= size.Height) return;
        button.OnClick.Invoke();
    }
}