using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public struct Vertex(Vector3 position, Vector2 uv, int material = 0)
{
    [SerializableField] public Vector3 Position = position;
    [SerializableField] public Vector2 UV = uv;
    [SerializableField] public int Material = material;
    public Vertex() : this(Vector3.Zero, Vector2.Zero) { }

    public void Load(float[] data, int position)
    {
        var pos = position * 6;
        data[pos] = Position.X;
        data[pos + 1] = Position.Y;
        data[pos + 2] = Position.Z;
        data[pos + 3] = UV.X;
        data[pos + 4] = UV.Y;
        data[pos + 5] = Material;
    }
}