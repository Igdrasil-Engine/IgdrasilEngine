using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Joystick;

public class JoystickHatBinding : IBinding
{
    [SerializableField] public int HatIndex;
    public JoystickHatBinding(int hatIndex)
    {
        HatIndex = hatIndex;
        foreach (var joystick in InputSystem.Joysticks)
            joystick.HatMoved += OnHatMoved;
        
    }

    private void OnHatMoved(IJoystick joystick, Hat hat)
    {
        if (hat.Index != HatIndex) return;
        Changed?.Invoke(joystick, hat.Position);
        
    }

    public event Action<IInputDevice, object?>? Changed;
}