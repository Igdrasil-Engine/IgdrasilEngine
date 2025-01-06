using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Utils;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Mouse;

public class MouseDoubleClickBinding : IBinding
{
    [SerializableField] public MouseButton Button;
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
    

    public event Action<IInputDevice, object?>? Changed;
}