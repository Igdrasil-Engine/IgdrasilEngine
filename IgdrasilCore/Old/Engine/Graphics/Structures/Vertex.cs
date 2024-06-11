using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public struct Vertex
{
    public Vector3 Position;
    public Color4<Rgba> Color;
    public Vector2 UV;

    public Vertex(Vector3 position, Color4<Rgba> color, Vector2 uv)
    {
        Position = position;
        Color = color;
        UV = uv;
    }
}