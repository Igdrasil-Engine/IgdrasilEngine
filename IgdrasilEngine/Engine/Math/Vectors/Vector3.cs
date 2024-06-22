using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEngine.Engine.Math.Vectors;

[Serializable]
public struct Vector3
{
    [SerializableField] public float X;
    [SerializableField] public float Y;
    [SerializableField] public float Z;
    public float LengthSquared => X * X + Y * Y + Z * Z;
    public float Length => MathF.Sqrt(LengthSquared);

    public static Vector3 Zero => new(0, 0, 0);
    public static Vector3 One => new(1, 1, 1);
    
    public static Vector3 Right => new(1, 0, 0);
    public static Vector3 Left => new(-1, 0, 0);
    
    public static Vector3 Up => new(0, 1, 0);
    public static Vector3 Down => new(0, -1, 0);
    
    public static Vector3 Forward => new(0, 0, 1);
    public static Vector3 Back => new(0, 0, -1);
    
    public Vector3(float x, float y, float z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public static Vector3 operator+(Vector3 a, Vector3 b)
    {
        return new Vector3(
            a.X + b.X,
            a.Y + b.Y,
            a.Z + b.Z
        );
    }
    public static Vector3 operator-(Vector3 a, Vector3 b)
    {
        return new Vector3(
            a.X - b.X,
            a.Y - b.Y,
            a.Z - b.Z
        );
    }
    public static Vector3 operator*(Vector3 a, Vector3 b)
    {
        return new Vector3(
            a.X * b.X,
            a.Y * b.Y,
            a.Z * b.Z
        );
    }
    public static Vector3 operator*(Vector3 a, float b)
    {
        return new Vector3(
            a.X * b,
            a.Y * b,
            a.Z * b
        );
    }
    public static Vector3 operator/(Vector3 a, Vector3 b)
    {
        return new Vector3(
            a.X / b.X,
            a.Y / b.Y,
            a.Z / b.Z
        );
    }
    public static Vector3 operator/(Vector3 a, float b)
    {
        return new Vector3(
            a.X / b,
            a.Y / b,
            a.Z / b
        );
    }
    
    public static float DistanceSquared(Vector3 a, Vector3 b)
    {
        return (a - b).LengthSquared;
    }

    public static float Distance(Vector3 a, Vector3 b)
    {
        return (a - b).Length;
    }
    
    public static float Dot(Vector3 a, Vector3 b)
    {
        return a.X * b.X + a.Y * b.Y + a.Z * b.Z;
    }

    public static Vector3 Cross(Vector3 a, Vector3 b)
    {
        return new Vector3(
            a.Y * b.Z - a.Z * b.Y,
            a.Z * b.X - a.X * b.Z,
            a.X * b.Y - a.Y * b.X
        );
    }


    public static Vector3 ComponentMin(Vector3 a, Vector3 b)
    {
        return new Vector3(
            MathF.Min(a.X, b.X),
            MathF.Min(a.Y, b.Y),
            MathF.Min(a.Z, b.Z)
        );
    }

    public static Vector3 ComponentMax(Vector3 a, Vector3 b)
    {
        return new Vector3(
            MathF.Max(a.X, b.X),
            MathF.Max(a.Y, b.Y),
            MathF.Max(a.Z, b.Z)
        );
    }
}