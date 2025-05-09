using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Math.Vectors;

[StructLayout(LayoutKind.Sequential)]
public struct Vector2
{
    [SerializableField, ShowInInspector] public float X;
    [SerializableField, ShowInInspector] public float Y;
    public float LengthSquared => X * X + Y * Y;
    public float Length => MathF.Sqrt(LengthSquared);
    
    /// <summary>
    /// Vector (0, 0)
    /// </summary>
    public static Vector2 Zero => new(0, 0);
    
    /// <summary>
    /// Vector (1, 0)
    /// </summary>
    public static Vector2 Right => new(1, 0);
    /// <summary>
    /// Vector (-1, 0)
    /// </summary>
    public static Vector2 Left => new(-1, 0);
    
    /// <summary>
    /// Vector (0, 1)
    /// </summary>
    public static Vector2 Up => new(0, 1);
    /// <summary>
    /// Vector (0, -1)
    /// </summary>
    public static Vector2 Down => new(0, -1);

    /// <summary>
    /// Vector (1, 1)
    /// </summary>
    public static Vector2 One => new(1, 1);
    public Vector2(float x, float y)
    {
        X = x;
        Y = y;
    }
    public Vector2(Vector2 original) : this(original.X, original.Y) { }
    public Vector2(Vector3 vec)
    {
        X = vec.X;
        Y = vec.Y;
    }
    
    public Vector2 Normalized => X == 0 && Y == 0 ? Zero : this / Length;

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
    public static Vector2 operator-(Vector2 vec)
    {
        return new Vector2(
            -vec.X,
            -vec.Y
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
    public static Vector2 operator*(float b, Vector2 a)
    {
        return a * b;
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

    public static Matrix3x2 operator *(Vector2 a, Vector3 b)
    {
        return new Matrix3x2(
            a.X * b.X,
            a.X * b.Y,
            a.X * b.Z,
            a.Y * b.X,
            a.Y * b.Y,
            a.Y * b.Z
        );
    }

    public static Matrix4x2 operator *(Vector2 a, Vector4 b)
    {
        return new Matrix4x2(
            a.X * b.X,
            a.X * b.Y,
            a.X * b.Z,
            a.X * b.W,
            a.Y * b.X,
            a.Y * b.Y,
            a.Y * b.Z,
            a.Y * b.W
        );
    }
    public static Vector2 operator *(Vector2 a, Matrix2x2 b)
    {
        return new Vector2(
            a.X * b.M11 + a.Y * b.M21,
            a.X * b.M12 + a.Y * b.M22
        );
    }

    public static Vector3 operator *(Vector2 a, Matrix3x2 b)
    {
        return new Vector3(
            a.X * b.M11 + a.Y * b.M21,
            a.X * b.M12 + a.Y * b.M22,
            a.X * b.M13 + a.Y * b.M23
        );
    }

    public static Vector4 operator *(Vector2 a, Matrix4x2 b)
    {
        return new Vector4(
            a.X * b.M11 + a.Y * b.M21,
            a.X * b.M12 + a.Y * b.M22,
            a.X * b.M13 + a.Y * b.M23,
            a.X * b.M14 + a.Y * b.M24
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
    public static Matrix2x2 CombinationMatrix(Vector2 a, Vector2 b)
    {
        return new Matrix2x2(
            a.X * b.X, a.X * b.Y,
            a.Y * b.X, a.Y * b.Y
        );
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

    public static Vector2 Lerp(Vector2 a, Vector2 b, float t)
    {
        return new Vector2(
            MathUtils.Lerp(a.X, b.X, t),
            MathUtils.Lerp(a.Y, b.Y, t)
        );
    }

    public override string ToString()
    {
        return $"({X:f4}, {Y:f4})";
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }

    public static Vector2 Abs(Vector2 vec)
    {
        return new Vector2(
            MathF.Abs(vec.X),
            MathF.Abs(vec.Y)
        );
    }
}