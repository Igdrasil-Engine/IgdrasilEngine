using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Render.Structures;

public struct Vertex
{
    [SerializableField] public Vector2 Position;
    [SerializableField] public Vector2 UV;
    [SerializableField] public Vector2 Color;

    public Vertex(Vector2 position, Vector2 uv, Vector2 color)
    {
        Position = position;
        UV = uv;
        Color = color;
    }

    public static int Size => Marshal.SizeOf<Vertex>();
}