using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Utils;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Mouse;

public class MouseButtonBinding : IBinding
{
    [SerializableField] public MouseButton Button;
    public MouseButtonBinding(MouseButton button)
    {
        Button = button;
        foreach (var mouse in InputSystem.Mice)
        {
            mouse.MouseUp += MouseUp;
            mouse.MouseDown += MouseDown;
        }
    }
    
    private void MouseDown(IMouse mouse, MouseButton button)
    {
        if (Button != button) return;
        Changed?.Invoke(mouse, true);
    }
    private void MouseUp(IMouse mouse, MouseButton button)
    {
        if (Button != button) return;
        Changed?.Invoke(mouse, null);
    }
    

    public event Action<IInputDevice, object?>? Changed;
}