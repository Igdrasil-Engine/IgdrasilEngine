using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEngine.Engine.Math.Vectors;

[Serializable]
public struct Vector4
{
    [SerializableField] public float X;
    [SerializableField] public float Y;
    [SerializableField] public float Z;
    [SerializableField] public float W;
    public float LengthSquared => X * X + Y * Y + Z * Z + W * W;
    public float Length => MathF.Sqrt(LengthSquared);

    public static Vector4 Zero => new(0, 0, 0, 0);
    public static Vector4 One => new(1, 1, 1, 1);
    
    public Vector4(float x, float y, float z, float w)
    {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }

    public static Vector4 operator+(Vector4 a, Vector4 b)
    {
        return new Vector4(
            a.X + b.X,
            a.Y + b.Y,
            a.Z + b.Z,
            a.W + b.W
        );
    }
    public static Vector4 operator-(Vector4 a, Vector4 b)
    {
        return new Vector4(
            a.X - b.X,
            a.Y - b.Y,
            a.Z - b.Z,
            a.W - b.W
        );
    }
    public static Vector4 operator*(Vector4 a, Vector4 b)
    {
        return new Vector4(
            a.X * b.X,
            a.Y * b.Y,
            a.Z * b.Z,
            a.W * b.W
        );
    }
    public static Vector4 operator*(Vector4 a, float b)
    {
        return new Vector4(
            a.X * b,
            a.Y * b,
            a.Z * b,
            a.W * b
        );
    }
    public static Vector4 operator/(Vector4 a, Vector4 b)
    {
        return new Vector4(
            a.X / b.X,
            a.Y / b.Y,
            a.Z / b.Z,
            a.W / b.W
        );
    }
    public static Vector4 operator/(Vector4 a, float b)
    {
        return new Vector4(
            a.X / b,
            a.Y / b,
            a.Z / b,
            a.W / b
        );
    }
    
    public static float DistanceSquared(Vector4 a, Vector4 b)
    {
        return (a - b).LengthSquared;
    }

    public static float Distance(Vector4 a, Vector4 b)
    {
        return (a - b).Length;
    }
    
    public static float Dot(Vector4 a, Vector4 b)
    {
        return a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;
    }

    public static Vector4 ComponentMin(Vector4 a, Vector4 b)
    {
        return new Vector4(
            MathF.Min(a.X, b.X),
            MathF.Min(a.Y, b.Y),
            MathF.Min(a.Z, b.Z),
            MathF.Min(a.W, b.W)
        );
    }

    public static Vector4 ComponentMax(Vector4 a, Vector4 b)
    {
        return new Vector4(
            MathF.Max(a.X, b.X),
            MathF.Max(a.Y, b.Y),
            MathF.Max(a.Z, b.Z),
            MathF.Max(a.W, b.W)
        );
    }
}