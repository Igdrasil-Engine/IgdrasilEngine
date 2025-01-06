using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Gamepad;

public class GamepadThumbstickBinding : IBinding
{
    [SerializableField] public int ThumbstickIndex;
    public GamepadThumbstickBinding(int thumbstickIndex)
    {
        ThumbstickIndex = thumbstickIndex;
        foreach (var gamepad in InputSystem.Gamepads)
            gamepad.ThumbstickMoved += OnThumbstickMoved;
        
    }

    private void OnThumbstickMoved(IGamepad gamepad, Thumbstick thumbstick)
    {
        if (thumbstick.Index != ThumbstickIndex) return;
        Changed?.Invoke(gamepad, new Vector2(thumbstick.X, thumbstick.Y));
        
    }

    public event Action<IInputDevice, object?>? Changed;
}