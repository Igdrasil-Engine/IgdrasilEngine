using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Events;
using IgdrasilEngine.Engine.Objects.Components;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Render.Systems;
using IgdrasilEngine.Engine.UI.Components;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace IgdrasilEngine.Engine.UI.Systems;


public class ButtonController : ECS.System
{
    public ButtonController(bool parallelUpdate = false) : base(false, false, parallelUpdate)
    {
    }

    public override void Update(Entity entity, float deltaTime)
    {
        if (!Input.GetButtonDown(MouseButton.Left)) return;
        var button = entity.GetFirstComponent<Button>();
        if (button == null) return;
        var drawable = entity.GetFirstComponent<DrawableData>();
        if (drawable == null) return;
        var transform = entity.GetFirstComponent<Transform>();
        if (transform == null) return;

        var t = transform.ToMatrix().Inverted();
        var point = t * new Vector3(
            Input.GetAxis(Properties.Get<string>("ScreenX")!),
            Input.GetAxis(Properties.Get<string>("ScreenY")!),
            1);

        var size = drawable.GetDrawableSize();
        if (point.X <= size.Min.X || point.X >= size.Max.X) return;
        if (point.Y <= size.Min.Y || point.Y >= size.Max.Y) return;
        button.OnClick.Invoke();
    }
}