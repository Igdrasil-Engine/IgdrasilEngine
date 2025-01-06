using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Mouse;

public class MouseDoubleClickBinding : IBinding<Vector2>
{
    public MouseButton Button;
    public MouseDoubleClickBinding(MouseButton button)
    {
        Button = button;
        foreach (var mouse in InputSystem.Mice)
            mouse.DoubleClick += Click;
        
    }

    private void Click(IMouse mouse, MouseButton button, System.Numerics.Vector2 pos)
    {
        if (Button != button) return;
        Changed?.Invoke(mouse, new Vector2(pos.X, pos.Y));
    }
    

    public event Action<IInputDevice, Vector2>? Changed;
}