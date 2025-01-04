using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Lines;

public struct Ray
{
    [SerializableField, ShowInInspector] public Vector2 Origin;
    [SerializableField, ShowInInspector] public Vector2 Direction;
    [SerializableField, ShowInInspector] public float Length;

    public Ray(Vector2 origin, Vector2 direction, float length = float.PositiveInfinity)
    {
        Origin = origin;
        Direction = direction;
        Length = length;
    }
}