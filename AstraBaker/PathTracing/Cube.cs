using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.AstraBaker.PathTracing;

public struct Cube
{
    public Vector3 Position;
    public Vector3 Size;
    public Quaternion Rotation;

    public Vector3 Color;
    public string ShaderName;

    public Cube(Vector3 position, Vector3 size, Quaternion rotation, Vector3 color, string shaderName)
    {
        Position = position;
        Size = size;
        Rotation = rotation;
        Color = color;
        ShaderName = shaderName;
    }
}