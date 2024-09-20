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
    private readonly Dictionary<Guid, Action<Vector2I>> _actions = new();
    public override void Start(Entity entity)
    {
        var transform = entity.GetFirstComponent<Transform>();
        var button = entity.GetFirstComponent<Button>();
        if (button == null) return;
        if (transform == null) return;
        var action = new Action<Vector2I>(pos => CreateCall(pos, transform, button));
        _actions.Add(entity.GUID, action);
        button.Invoker += action;
    }

    public override void End(Entity entity)
    {
        var transform = entity.GetFirstComponent<Transform>();
        var button = entity.GetFirstComponent<Button>();
        if (button == null) return;
        if (transform == null) return;
        button.Invoker += _actions[entity.GUID];
        _actions.Remove(entity.GUID);
    }

    private static void CreateCall(Vector2I pos, Transform transform, Button button)
    {
        var scene = SceneManager.Current;
        if (scene is null) return;
        foreach (var state in scene.Cameras.Select(camera => camera.GetFirstComponent<CameraState>()))
        {
            if (state?.Viewport == null) return;
            var worldPos = state.Viewport.ScreenToWorld(pos);
            var aabb = transform.AABB;
            if (worldPos.X < aabb.Min.X) continue;
            if (worldPos.X > aabb.Max.X) continue;
            if (worldPos.Y < aabb.Min.Y) continue;
            if (worldPos.Y > aabb.Max.Y) continue;
            button.OnClick.Invoke();
            return;
        }
    }
}