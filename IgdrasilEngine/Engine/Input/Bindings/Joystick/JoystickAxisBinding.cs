using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Joystick;

public class JoystickAxisBinding : IBinding
{
    [SerializableField] public int AxisIndex;
    public JoystickAxisBinding(int axisIndex)
    {
        AxisIndex = axisIndex;
        foreach (var joystick in InputSystem.Joysticks)
            joystick.AxisMoved += OnAxisMoved;
        
    }

    private void OnAxisMoved(IJoystick joystick, Axis axis)
    {
        if (axis.Index != AxisIndex) return;
        Changed?.Invoke(joystick, axis.Position);
        
    }

    public event Action<IInputDevice, object?>? Changed;
}