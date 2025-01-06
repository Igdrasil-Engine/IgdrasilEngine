using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Gamepad;

public class GamepadButtonBinding : IBinding<bool>
{
    public Func<Button, bool> Selector;
    public GamepadButtonBinding(Func<Button, bool> selector)
    {
        Selector = selector;
        foreach (var gamepad in InputSystem.Gamepads)
        {
            gamepad.ButtonDown += OnButtonDown;
            gamepad.ButtonUp += OnButtonUp;
        }
    }

    private void OnButtonDown(IGamepad gamepad, Button button)
    {
        if (!Selector.Invoke(button)) return;
        Changed?.Invoke(gamepad, true);
    }
    private void OnButtonUp(IGamepad gamepad, Button button)
    {
        if (!Selector.Invoke(button)) return;
        Changed?.Invoke(gamepad, false);
    }

    public event Action<IInputDevice, bool>? Changed;
}