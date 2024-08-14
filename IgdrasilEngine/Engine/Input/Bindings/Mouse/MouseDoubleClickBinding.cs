using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Mouse;

public class MouseDoubleClickBinding : IBinding
{
    [SerializableField] public MouseButton Button;
    public MouseDoubleClickBinding(MouseButton button)
    {
        Button = button;
        foreach (var mouse in InputSystem.Mice)
        {
            mouse.DoubleClick += Click;
        }
    }

    private void Click(IMouse mouse, MouseButton button, System.Numerics.Vector2 pos)
    {
        if (Button != button) return;
        Changed?.Invoke(new Vector2(pos.X, pos.Y));
    }
    

    public event Action<object?>? Changed;
}