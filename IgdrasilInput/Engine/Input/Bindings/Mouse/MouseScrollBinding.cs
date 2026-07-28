using IgdrasilEngine.Engine.Mathematics.Vectors;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Mouse;

public class MouseScrollBinding : IBinding<FVector2>
{
    public MouseScrollBinding()
    {
        foreach (var mouse in InputSystem.Mice)
            mouse.Scroll += Scroll;
    }

    private void Scroll(IMouse mouse, ScrollWheel wheel)
    {
        Changed?.Invoke(mouse, new FVector2(wheel.X, wheel.Y));
        
    }
    

    public event Action<IInputDevice, FVector2>? Changed;
}