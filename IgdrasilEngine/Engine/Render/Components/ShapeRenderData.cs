using IgdrasilEngine.Engine.Graphics;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Render.Components;

public class ShapeRenderData : DrawableData
{
    public Shape? Shape = null;
    public override IDrawable? GetDrawable()
    {
        return Shape;
    }

    public override Box2 GetDrawableSize()
    {
        if (Shape == null) return default;
        var size = Shape.GetGlobalBounds();
        return new Box2(0, 0,
            size.Width * Shape.Scale.X,
            size.Height * Shape.Scale.Y
        );
    }
}