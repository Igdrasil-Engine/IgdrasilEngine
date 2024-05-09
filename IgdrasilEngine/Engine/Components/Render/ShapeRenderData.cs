using SFML.Graphics;
using SFML.System;

namespace IgdrasilEngine.Engine.Components.Render;

public class ShapeRenderData : DrawableData
{
    public Shape? Shape = null;
    public override Drawable? GetDrawable()
    {
        return Shape;
    }

    public override Vector2f GetDrawableSize()
    {
        if (Shape == null) return default;
        var size = Shape.GetGlobalBounds();
        return new Vector2f(
            size.Width * Shape.Scale.X,
            size.Height * Shape.Scale.Y
        );
    }
}