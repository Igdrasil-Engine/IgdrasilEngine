using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.SceneManagement;
using Silk.NET.Input;
using Button = IgdrasilEngine.Engine.UI.Components.Button;

namespace IgdrasilEngine.Engine.UI.Systems;

public class ButtonController : ECS.System
{
    public override void Start(Entity entity)
    {
        var transform = entity.GetFirstComponent<Transform>();
        var button = entity.GetFirstComponent<Button>();
        if (button == null) return;
        if (transform == null) return;
        button.Invoker += pos => CreateCall(pos, transform, button);
    }

    public override void End(Entity entity)
    {
        var transform = entity.GetFirstComponent<Transform>();
        var button = entity.GetFirstComponent<Button>();
        if (button == null) return;
        if (transform == null) return;
        // TODO: Destroy Call
    }

    private static void CreateCall(Vector2I pos, Transform transform, Button button)
    {
        var scene = SceneManager.Current;
        if (scene is null) return;
        foreach (var state in scene.Cameras.Select(camera => camera.GetFirstComponent<CameraState>()))
        {
            if (state?.Viewport == null) return;
            var worldPos = state.Viewport.ScreenToWorld(pos);
            var delta = Vector2.Abs(new Vector2(worldPos.X, worldPos.Y) - transform.Position);
            if (delta.X > transform.Scale.X) continue;
            if (delta.Y > transform.Scale.Y) continue;
            button.OnClick.Invoke();
            return;
        }
    }
}