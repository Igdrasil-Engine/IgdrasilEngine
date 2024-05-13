using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Drawables;
using IgdrasilEngine.Engine.Graphics.Structures;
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
        return Shape.GetBounds();
    }
}