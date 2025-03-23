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
        int sizeX, sizeY;
        if (Igdrasil.Window != null)
        {
            sizeX = Igdrasil.Window.Window.Size.X;
            sizeY = Igdrasil.Window.Window.Size.Y;
        }
        else
        {
            sizeX = 1280;
            sizeY = 720;
        }
        Changed?.Invoke(mouse, new Vector2(pos.X / sizeX, pos.Y / sizeY));
    }

    public event Action<IInputDevice, Vector2>? Changed;
}