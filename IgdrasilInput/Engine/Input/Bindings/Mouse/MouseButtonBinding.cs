using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Mouse;

public class MouseButtonBinding : IBinding<bool>
{
    public MouseButton Button;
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
        Changed?.Invoke(mouse, false);
    }
    

    public event Action<IInputDevice, bool>? Changed;
}