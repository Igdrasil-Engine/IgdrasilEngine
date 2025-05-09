using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Math.Vectors;

[StructLayout(LayoutKind.Sequential)]
public struct Vector3
{
    [SerializableField, ShowInInspector] public float X;
    [SerializableField, ShowInInspector] public float Y;
    [SerializableField, ShowInInspector] public float Z;
    public float LengthSquared => X * X + Y * Y + Z * Z;
    public float Length => MathF.Sqrt(LengthSquared);
    public Vector3 Normalized => X == 0 && Y == 0 && Z == 0 ? Zero : this / Length;

    /// <summary>
    /// Vector (0, 0, 0)
    /// </summary>
    public static Vector3 Zero => new(0, 0, 0);
    
    /// <summary>
    /// Vector (1, 0, 0)
    /// </summary>
    public static Vector3 Right => new(1, 0, 0);
    /// <summary>
    /// Vector (-1, 0, 0)
    /// </summary>
    public static Vector3 Left => new(-1, 0, 0);
    
    /// <summary>
    /// Vector (0, 1, 0)
    /// </summary>
    public static Vector3 Up => new(0, 1, 0);
    /// <summary>
    /// Vector (0, -1, 0)
    /// </summary>
    public static Vector3 Down => new(0, -1, 0);
    
    /// <summary>
    /// Vector (0, 0, 1)
    /// </summary>
    public static Vector3 Forward => new(0, 0, 1);
    /// <summary>
    /// Vector (0, 0, -1)
    /// </summary>
    public static Vector3 Back => new(0, 0, -1);
    
    /// <summary>
    /// Vector (1, 1, 1)
    /// </summary>
    public static Vector3 One => new(1, 1, 1);
    
    public Vector3(float x, float y, float z)
    {
        X = x;
        Y = y;
        Z = z;
    }
    public Vector3(Vector3 original) : this(original.X, original.Y, original.Z) { }
    
    public Vector3(Vector2 vec, float z = 1)
    {
        X = vec.X;
        Y = vec.Y;
        Z = z;
    }
    public Vector3(Vector4 vec)
    {
        X = vec.X / vec.W;
        Y = vec.Y / vec.W;
        Z = vec.Z / vec.W;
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

    public static Vector3 operator -(Vector3 vec)
    {
        return new Vector3(
            -vec.X,
            -vec.Y,
            -vec.Z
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
    public static Vector3 operator*(float b, Vector3 a)
    {
        return a * b;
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
    public static Matrix2x3 operator *(Vector3 a, Vector2 b)
    {
        return new Matrix2x3(
            a.X * b.X,
            a.X * b.Y,
            a.Y * b.X,
            a.Y * b.Y,
            a.Z * b.X,
            a.Z * b.Y
        );
    }

    public static Matrix4x3 operator *(Vector3 a, Vector4 b)
    {
        return new Matrix4x3(
            a.X * b.X,
            a.X * b.Y,
            a.X * b.Z,
            a.X * b.W,
            a.Y * b.X,
            a.Y * b.Y,
            a.Y * b.Z,
            a.Y * b.W,
            a.Z * b.X,
            a.Z * b.Y,
            a.Z * b.Z,
            a.Z * b.W
        );
    }
    public static Vector2 operator *(Vector3 a, Matrix2x3 b)
    {
        return new Vector2(
            a.X * b.M11 + a.Y * b.M21 + a.Z * b.M31,
            a.X * b.M12 + a.Y * b.M22 + a.Z * b.M32
        );
    }

    public static Vector3 operator *(Vector3 a, Matrix3x3 b)
    {
        return new Vector3(
            a.X * b.M11 + a.Y * b.M21 + a.Z * b.M31,
            a.X * b.M12 + a.Y * b.M22 + a.Z * b.M32,
            a.X * b.M13 + a.Y * b.M23 + a.Z * b.M33
        );
    }

    public static Vector4 operator *(Vector3 a, Matrix4x3 b)
    {
        return new Vector4(
            a.X * b.M11 + a.Y * b.M21 + a.Z * b.M31,
            a.X * b.M12 + a.Y * b.M22 + a.Z * b.M32,
            a.X * b.M13 + a.Y * b.M23 + a.Z * b.M33,
            a.X * b.M14 + a.Y * b.M24 + a.Z * b.M34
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
    public static Matrix3x3 CombinationMatrix(Vector3 a, Vector3 b)
    {
        return new Matrix3x3(
            a.X * b.X, a.X * b.Y, a.X * b.Z,
            a.Y * b.X, a.Y * b.Y, a.Y * b.Z,
            a.Z * b.X, a.Z * b.Y, a.Z * b.Z
        );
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
    public static Vector3 Lerp(Vector3 a, Vector3 b, float t)
    {
        return new Vector3(
            MathUtils.Lerp(a.X, b.X, t),
            MathUtils.Lerp(a.Y, b.Y, t),
            MathUtils.Lerp(a.Z, b.Z, t)
        );
    }
    public static Vector3 Abs(Vector3 vec)
    {
        return new Vector3(
            MathF.Abs(vec.X),
            MathF.Abs(vec.Y),
            MathF.Abs(vec.Z)
        );
    }
    public override string ToString()
    {
        return $"({X:f4}, {Y:f4}, {Z:f4})";
    }
    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y, Z);
    }
}