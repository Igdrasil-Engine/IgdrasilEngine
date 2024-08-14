using IgdrasilEngine.Editor.Attributes;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Joystick;

public class JoystickHatBinding : IBinding
{
    [SerializableField] public int HatIndex;
    public JoystickHatBinding(int hatIndex)
    {
        HatIndex = hatIndex;
        foreach (var gamepad in InputSystem.Joysticks)
            gamepad.HatMoved += OnHatMoved;
        
    }

    private void OnHatMoved(IJoystick gamepad, Hat hat)
    {
        if (hat.Index != HatIndex) return;
        Changed?.Invoke(hat.Position);
        
    }

    public event Action<object?>? Changed;
}