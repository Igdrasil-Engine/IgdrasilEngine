using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Matrices;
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
            var objPos = Matrix3x3.Expand(transform.ToMatrix()).Inverted() * new Vector4(worldPos);
            var delta = Vector4.Abs(objPos);
            if (delta.X > 0.5) continue;
            if (delta.Y > 0.5) continue;
            button.OnClick.Invoke();
            return;
        }
    }
}