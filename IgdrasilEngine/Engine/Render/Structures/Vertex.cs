using System.Runtime.InteropServices;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Render.Structures;

public struct Vertex(Vector2 position, Vector2 uv)
{
    [SerializableField] public Vector2 Position = position;
    [SerializableField] public Vector2 UV = uv;
    public Vertex() : this(Vector2.Zero, Vector2.Zero) { }

    public void Load(float[] data, int position)
    {
        var pos = position * 4;
        data[pos] = Position.X;
        data[pos + 1] = Position.Y;
        data[pos + 2] = UV.X;
        data[pos + 3] = UV.Y;
    }
}