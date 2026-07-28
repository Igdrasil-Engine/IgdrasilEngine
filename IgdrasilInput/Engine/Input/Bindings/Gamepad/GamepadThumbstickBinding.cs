using IgdrasilEngine.Engine.Mathematics.Vectors;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Gamepad;

public class GamepadThumbstickBinding : IBinding<FVector2>
{
    public int ThumbstickIndex;
    public float ThumbstickThreshold = 1e-5f;
    
    public GamepadThumbstickBinding(int thumbstickIndex)
    {
        ThumbstickIndex = thumbstickIndex;
        foreach (var gamepad in InputSystem.Gamepads)
            gamepad.ThumbstickMoved += OnThumbstickMoved;
        
    }

    private void OnThumbstickMoved(IGamepad gamepad, Thumbstick thumbstick)
    {
        if (thumbstick.Index != ThumbstickIndex) return;
        if (thumbstick.Position < ThumbstickThreshold) 
            Changed?.Invoke(gamepad, FVector2.Zero);
        Changed?.Invoke(gamepad, new FVector2(thumbstick.X, thumbstick.Y));
    }

    public event Action<IInputDevice, FVector2>? Changed;
}