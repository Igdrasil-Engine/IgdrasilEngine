using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Mouse;

public class MouseMoveBinding : IBinding<Vector2>
{
    public MouseMoveBinding()
    {
        foreach (var mouse in InputSystem.Mice)
            mouse.MouseMove += MouseMove;
        
    }

    private void MouseMove(IMouse mouse, System.Numerics.Vector2 pos)
    {
        Changed?.Invoke(mouse, new Vector2(pos.X, pos.Y));
    }

    public event Action<IInputDevice, Vector2>? Changed;
}