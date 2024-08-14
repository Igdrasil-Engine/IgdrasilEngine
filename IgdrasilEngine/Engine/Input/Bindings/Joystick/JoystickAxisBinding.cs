using IgdrasilEngine.Editor.Attributes;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Joystick;

public class JoystickAxisBinding : IBinding
{
    [SerializableField] public int AxisIndex;
    public JoystickAxisBinding(int axisIndex)
    {
        AxisIndex = axisIndex;
        foreach (var gamepad in InputSystem.Joysticks)
            gamepad.AxisMoved += OnAxisMoved;
        
    }

    private void OnAxisMoved(IJoystick gamepad, Axis axis)
    {
        if (axis.Index != AxisIndex) return;
        Changed?.Invoke(axis.Position);
        
    }

    public event Action<object?>? Changed;
}