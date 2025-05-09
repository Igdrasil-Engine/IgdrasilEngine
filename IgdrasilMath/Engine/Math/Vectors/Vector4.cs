using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Math.Vectors;

[StructLayout(LayoutKind.Sequential)]
public struct Vector4 : IEquatable<Vector4>
{
    [SerializableField, ShowInInspector] public float X;
    [SerializableField, ShowInInspector] public float Y;
    [SerializableField, ShowInInspector] public float Z;
    [SerializableField, ShowInInspector] public float W;
    public float LengthSquared => X * X + Y * Y + Z * Z + W * W;
    public float Length => MathF.Sqrt(LengthSquared);
    
    public Quaternion ToQuaternion() => new(X, Y, Z, W);

    /// <summary>
    /// Vector (0, 0, 0, 0)
    /// </summary>
    public static Vector4 Zero => new(0, 0, 0, 0);
    
    /// <summary>
    /// Vector (1, 0, 0, 0)
    /// </summary>
    public static Vector4 Right => new(1, 0, 0, 0);
    /// <summary>
    /// Vector (-1, 0, 0, 0)
    /// </summary>
    public static Vector4 Left => new(-1, 0, 0, 0);
    
    /// <summary>
    /// Vector (0, 1, 0, 0)
    /// </summary>
    public static Vector4 Up => new(0, 1, 0, 0);
    /// <summary>
    /// Vector (0, -1, 0, 0)
    /// </summary>
    public static Vector4 Down => new(0, -1, 0, 0);
    
    /// <summary>
    /// Vector (0, 0, 1, 0)
    /// </summary>
    public static Vector4 Forward => new(0, 0, 1, 0);
    /// <summary>
    /// Vector (0, 0, -1, 0)
    /// </summary>
    public static Vector4 Back => new(0, 0, -1, 0);
    
    
    /// <summary>
    /// Vector (0, 0, 0, 1)
    /// </summary>
    public static Vector4 Ana => new(0, 0, 0, 1);
    /// <summary>
    /// Vector (0, 0, 0, -1)
    /// </summary>
    public static Vector4 Kata => new(0, 0, 0, -1);
    
    /// <summary>
    /// Vector (1, 1, 1, 1)
    /// </summary>
    public static Vector4 One => new(1, 1, 1, 1);
    
    public Vector4(float x, float y, float z, float w)
    {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }
    public Vector4(Vector4 original) : this(original.X, original.Y, original.Z, original.W) { }
    public Vector4(Vector3 vec, float w = 1)
    {
        X = vec.X;
        Y = vec.Y;
        Z = vec.Z;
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

    public static Vector4 operator -(Vector4 vec)
    {
        return new Vector4(
            -vec.X,
            -vec.Y,
            -vec.Z,
            -vec.W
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
    public static Vector4 operator*(float b, Vector4 a)
    {
        return a * b;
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
    public static Matrix2x4 operator *(Vector4 a, Vector2 b)
    {
        return new Matrix2x4(
            a.X * b.X,
            a.X * b.Y,
            a.Y * b.X,
            a.Y * b.Y,
            a.Z * b.X,
            a.Z * b.Y,
            a.W * b.X,
            a.W * b.Y
        );
    }

    public static Matrix3x4 operator *(Vector4 a, Vector3 b)
    {
        return new Matrix3x4(
            a.X * b.X,
            a.X * b.Y,
            a.X * b.Z,
            a.Y * b.X,
            a.Y * b.Y,
            a.Y * b.Z,
            a.Z * b.X,
            a.Z * b.Y,
            a.Z * b.Z,
            a.W * b.X,
            a.W * b.Y,
            a.W * b.Z
        );
    }
    public static Vector2 operator *(Vector4 a, Matrix2x4 b)
    {
        return new Vector2(
            a.X * b.M11 + a.Y * b.M21 + a.Z * b.M31 + a.W * b.M41,
            a.X * b.M12 + a.Y * b.M22 + a.Z * b.M32 + a.W * b.M42
        );
    }

    public static Vector3 operator *(Vector4 a, Matrix3x4 b)
    {
        return new Vector3(
            a.X * b.M11 + a.Y * b.M21 + a.Z * b.M31 + a.W * b.M41,
            a.X * b.M12 + a.Y * b.M22 + a.Z * b.M32 + a.W * b.M42,
            a.X * b.M13 + a.Y * b.M23 + a.Z * b.M33 + a.W * b.M43
        );
    }

    public static Vector4 operator *(Vector4 a, Matrix4x4 b)
    {
        return new Vector4(
            a.X * b.M11 + a.Y * b.M21 + a.Z * b.M31 + a.W * b.M41,
            a.X * b.M12 + a.Y * b.M22 + a.Z * b.M32 + a.W * b.M42,
            a.X * b.M13 + a.Y * b.M23 + a.Z * b.M33 + a.W * b.M43,
            a.X * b.M14 + a.Y * b.M24 + a.Z * b.M34 + a.W * b.M44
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
    public static Matrix4x4 CombinationMatrix(Vector4 a, Vector4 b)
    {
        return new Matrix4x4(
            a.X * b.X, a.X * b.Y, a.X * b.Z, a.X * b.W,
            a.Y * b.X, a.Y * b.Y, a.Y * b.Z, a.Y * b.W,
            a.Z * b.X, a.Z * b.Y, a.Z * b.Z, a.Z * b.W,
            a.W * b.X, a.W * b.Y, a.W * b.Z, a.W * b.W
        );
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
    public static Vector4 Lerp(Vector4 a, Vector4 b, float t)
    {
        return new Vector4(
            MathUtils.Lerp(a.X, b.X, t),
            MathUtils.Lerp(a.Y, b.Y, t),
            MathUtils.Lerp(a.Z, b.Z, t),
            MathUtils.Lerp(a.W, b.W, t)
        );
    }
    public static Vector4 Abs(Vector4 vec)
    {
        return new Vector4(
            MathF.Abs(vec.X),
            MathF.Abs(vec.Y),
            MathF.Abs(vec.Z),
            MathF.Abs(vec.W)
        );
    }
    public override string ToString()
    {
        return $"({X:f4}, {Y:f4}, {Z:f4}, {W:f4})";
    }
    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y, Z, W);
    }

    public bool Equals(Vector4 other)
    {
        return X.Equals(other.X) && Y.Equals(other.Y) && Z.Equals(other.Z) && W.Equals(other.W);
    }

    public override bool Equals(object? obj)
    {
        return obj is Vector4 other && Equals(other);
    }
}