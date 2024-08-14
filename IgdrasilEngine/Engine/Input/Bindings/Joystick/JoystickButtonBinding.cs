using IgdrasilEngine.Editor.Attributes;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Joystick;

public class JoystickButtonBinding : IBinding
{
    [SerializableField] public Func<Button, bool> Selector;
    public JoystickButtonBinding(Func<Button, bool> selector)
    {
        Selector = selector;
        foreach (var gamepad in InputSystem.Joysticks)
        {
            gamepad.ButtonDown += OnButtonDown;
            gamepad.ButtonUp += OnButtonUp;
        }
    }

    private void OnButtonDown(IJoystick gamepad, Button button)
    {
        if (!Selector.Invoke(button)) return;
        Changed?.Invoke(true);
    }
    private void OnButtonUp(IJoystick gamepad, Button button)
    {
        if (!Selector.Invoke(button)) return;
        Changed?.Invoke(null);
    }

    public event Action<object?>? Changed;
}