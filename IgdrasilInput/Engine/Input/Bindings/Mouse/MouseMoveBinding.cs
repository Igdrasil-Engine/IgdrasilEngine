using IgdrasilEngine.Engine.Mathematics.Vectors;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Mouse;

public class MouseMoveBinding : IBinding<FVector2>
{
    public MouseMoveBinding()
    {
        foreach (var mouse in InputSystem.Mice)
            mouse.MouseMove += MouseMove;
        
    }

    private void MouseMove(IMouse mouse, System.Numerics.Vector2 pos)
    {
        Changed?.Invoke(mouse, new FVector2(pos.X / InputSystem.ClientWidth, pos.Y / InputSystem.ClientHeight));
    }

    public event Action<IInputDevice, FVector2>? Changed;
}
