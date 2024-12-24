using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Input;
using IgdrasilEngine.Engine.Input.Actions;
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
    private readonly Dictionary<Guid, (Action<IInputDevice, object?> call, Action<InputSystem?> connect, Action<InputSystem?> disconnect)> _actions = new();
    public override void OnStart(Entity entity)
    {
        var transform = entity.GetFirstComponent<Transform>();
        var button = entity.GetFirstComponent<Button>();
        if (button == null) return;
        if (transform == null) return;
        
        var call = new Action<IInputDevice, object?>((_, o) => CreateCall((Vector2I)o, transform, button));
        var connect = new Action<InputSystem?>(_ => ConnectToInputSystem(button, call));
        var disconnect = new Action<InputSystem?>(_ => DisconnectFromInputSystem(button, call));
        
        _actions.Add(entity.GUID, (call, connect, disconnect));
        ConnectToInputSystem(button, call);
        InputSystem.InputSystemChangingCompleted += connect;
        InputSystem.InputSystemChangingStarted += disconnect;
    }

    public override void OnEnd(Entity entity)
    {
        var transform = entity.GetFirstComponent<Transform>();
        var button = entity.GetFirstComponent<Button>();
        if (button == null) return;
        if (transform == null) return;
        
        InputSystem.InputSystemChangingStarted -= _actions[entity.GUID].disconnect;
        InputSystem.InputSystemChangingCompleted -= _actions[entity.GUID].connect;
        DisconnectFromInputSystem(button, _actions[entity.GUID].call);
        _actions.Remove(entity.GUID);
    }


    private static void ConnectToInputSystem(Button button, Action<IInputDevice, object?> action)
    {
        if (InputSystem.ActiveInputSystem == null) return;
        InputSystem.ActiveInputSystem[button.ActionName].Performed += action;
    }
    private static void DisconnectFromInputSystem(Button button, Action<IInputDevice, object?> action)
    {
        if (InputSystem.ActiveInputSystem == null) return;
        InputSystem.ActiveInputSystem[button.ActionName].Performed -= action;
    }
    private static void CreateCall(Vector2I pos, Transform transform, Button button)
    {
        var scene = SceneManager.Current;
        if (scene is null) return;
        var tm = Matrix3x3.Expand(transform.ToMatrix()).Inverted();
        var aabb = transform.BoundaryBox;
        foreach (var state in scene.Cameras.Select(camera => camera.GetFirstComponent<CameraState>()))
        {
            if (state?.Viewport == null) return;
            var worldPos = state.Viewport.ScreenToWorld(pos);
            var localPos = tm * new Vector4(worldPos);
            if (localPos.X < aabb.Min.X) continue;
            if (localPos.X > aabb.Max.X) continue;
            if (localPos.Y < aabb.Min.Y) continue;
            if (localPos.Y > aabb.Max.Y) continue;
            button.Click();
            return;
        }
    }
}