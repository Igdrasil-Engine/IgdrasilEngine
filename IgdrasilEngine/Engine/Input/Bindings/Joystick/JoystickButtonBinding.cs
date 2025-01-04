using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Joystick;

public class JoystickButtonBinding : IBinding
{
    [SerializableField] public Func<Button, bool> Selector;
    public JoystickButtonBinding(Func<Button, bool> selector)
    {
        Selector = selector;
        foreach (var joystick in InputSystem.Joysticks)
        {
            joystick.ButtonDown += OnButtonDown;
            joystick.ButtonUp += OnButtonUp;
        }
    }

    private void OnButtonDown(IJoystick joystick, Button button)
    {
        if (!Selector.Invoke(button)) return;
        Changed?.Invoke(joystick, true);
    }
    private void OnButtonUp(IJoystick joystick, Button button)
    {
        if (!Selector.Invoke(button)) return;
        Changed?.Invoke(joystick, null);
    }

    public event Action<IInputDevice, object?>? Changed;
}