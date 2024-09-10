using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Lines;

public struct Ray
{
    public Vector2 Origin;
    public Vector2 Direction;
    public float Length;

    public Ray(Vector2 origin, Vector2 direction, float length = float.PositiveInfinity)
    {
        Origin = origin;
        Direction = direction;
        Length = length;
    }
}