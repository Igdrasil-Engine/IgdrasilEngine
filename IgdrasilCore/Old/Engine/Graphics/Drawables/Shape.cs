using IgdrasilEngine.Engine.Graphics.StateProcessors;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.SceneManagement;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics.Drawables;

public class Shape : GameObject, IDrawable, ITransformable
{
    public Vertex[] Vertices;
    public Vector2 Scale { get; set; }
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Vector2 Center { get; set; }

    private Box2 _box;

    public Shape(Vertex[] vertices)
    {
        Vertices = vertices;
        var min = new Vector2(0, 0);
        var max = new Vector2(0, 0);
        foreach (var vertex in Vertices)
        {
            min.X = MathF.Min(min.X, vertex.Position.X);
            min.Y = MathF.Min(min.Y, vertex.Position.Y);
            
            max.X = MathF.Max(max.X, vertex.Position.X);
            max.Y = MathF.Max(max.Y, vertex.Position.Y);
        }
        _box = new Box2(min, max);
    }

    public void Draw(RenderContext context, RenderState state)
    {
        // TODO: Triangulation and drawing
    }

    public Box2 GetBounds()
    {
        return new Box2(_box.Min, _box.Max);
    }
}