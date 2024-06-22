using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEngine.Engine.Math.Vectors;

[Serializable]
public struct Vector2
{
    [SerializableField] public float X;
    [SerializableField] public float Y;
    public float LengthSquared => X * X + Y * Y;
    public float Length => MathF.Sqrt(LengthSquared);
    
    public static Vector2 Zero => new(0, 0);
    public static Vector2 One => new(1, 1);
    
    public static Vector2 Right => new(1, 0);
    public static Vector2 Left => new(-1, 0);
    
    public static Vector2 Up => new(0, 1);
    public static Vector2 Down => new(0, -1);

    public Vector2(float x, float y)
    {
        X = x;
        Y = y;
    }
    
    
    public static Vector2 operator+(Vector2 a, Vector2 b)
    {
        return new Vector2(
            a.X + b.X,
            a.Y + b.Y
        );
    }
    public static Vector2 operator-(Vector2 a, Vector2 b)
    {
        return new Vector2(
            a.X - b.X,
            a.Y - b.Y
        );
    }
    public static Vector2 operator*(Vector2 a, Vector2 b)
    {
        return new Vector2(
            a.X * b.X,
            a.Y * b.Y
        );
    }
    public static Vector2 operator*(Vector2 a, float b)
    {
        return new Vector2(
            a.X * b,
            a.Y * b
        );
    }
    public static Vector2 operator/(Vector2 a, Vector2 b)
    {
        return new Vector2(
            a.X / b.X,
            a.Y / b.Y
        );
    }
    public static Vector2 operator/(Vector2 a, float b)
    {
        return new Vector2(
            a.X / b,
            a.Y / b
        );
    }
    
    public static float DistanceSquared(Vector2 a, Vector2 b)
    {
        return (a - b).LengthSquared;
    }

    public static float Distance(Vector2 a, Vector2 b)
    {
        return (a - b).Length;
    }
    
    public static float Dot(Vector2 a, Vector2 b)
    {
        return a.X * b.X + a.Y * b.Y;
    }
    
    public static float Cross(Vector2 a, Vector2 b)
    {
        return a.X * b.Y - a.Y * b.X;
    }
    
    public static Vector2 ComponentMin(Vector2 a, Vector2 b)
    {
        return new Vector2(
            MathF.Min(a.X, b.X),
            MathF.Min(a.Y, b.Y)
        );
    }

    public static Vector2 ComponentMax(Vector2 a, Vector2 b)
    {
        return new Vector2(
            MathF.Max(a.X, b.X),
            MathF.Max(a.Y, b.Y)
        );
    }
}