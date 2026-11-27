using IgdrasilEngine.Engine.Mathematics.Vectors;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Mouse;

public class MouseClickBinding : IBinding<FVector2>
{
    public MouseButton Button;
    public MouseClickBinding(MouseButton button)
    {
        Button = button;
        foreach (var mouse in InputSystem.Mice)
            mouse.Click += Click;
        
    }

    private void Click(IMouse mouse, MouseButton button, System.Numerics.Vector2 pos)
    {
        if (Button != button) return;
        Changed?.Invoke(mouse, new FVector2(pos.X / InputSystem.ClientWidth, pos.Y / InputSystem.ClientHeight));
    }
    

    public event Action<IInputDevice, FVector2>? Changed;
}
