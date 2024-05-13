using IgdrasilEngine.Engine.Graphics.StateProcessors;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics.Drawables;

public class Shape : IDrawable, ITransformable
{
    // TODO: Shape structure
    public Vector2 Scale { get; set; }
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Vector2 Center { get; set; }

    public void Draw(RenderContext context, RenderState state)
    {
        throw new NotImplementedException();
    }

    public Box2 GetBounds()
    {
        throw new NotImplementedException();
    }
}