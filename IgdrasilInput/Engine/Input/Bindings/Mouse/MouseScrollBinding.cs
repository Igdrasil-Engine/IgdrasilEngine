using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Mouse;

public class MouseScrollBinding : IBinding<Vector2>
{
    public MouseScrollBinding()
    {
        foreach (var mouse in InputSystem.Mice)
            mouse.Scroll += Scroll;
    }

    private void Scroll(IMouse mouse, ScrollWheel wheel)
    {
        Changed?.Invoke(mouse, new Vector2(wheel.X, wheel.Y));
        
    }
    

    public event Action<IInputDevice, Vector2>? Changed;
}