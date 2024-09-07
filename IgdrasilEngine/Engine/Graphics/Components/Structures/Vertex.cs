using System.Runtime.InteropServices;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Graphics.Components.Structures;

public struct Vertex
{
    public Vector2 Position;
    public Vector2 UV;
    public Vector2 Color;

    public Vertex(Vector2 position, Vector2 uv, Vector2 color)
    {
        Position = position;
        UV = uv;
        Color = color;
    }

    public static int Size => Marshal.SizeOf<Vertex>();
}