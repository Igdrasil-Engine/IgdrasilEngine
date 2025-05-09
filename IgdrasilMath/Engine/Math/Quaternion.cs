using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math;

[StructLayout(LayoutKind.Sequential)]
public struct Quaternion : IEquatable<Quaternion>
{
    [SerializableField, ShowInInspector] public float X;
    [SerializableField, ShowInInspector] public float Y;
    [SerializableField, ShowInInspector] public float Z;
    [SerializableField, ShowInInspector] public float W;
    public float LengthSquared => X * X + Y * Y + Z * Z + W * W;
    public float Length => MathF.Sqrt(LengthSquared);
    public Vector4 ToVector4() => new(X, Y, Z, W);
    public Quaternion(float x, float y, float z, float w)
    {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }
    public Quaternion(Vector3 axis, float angle)
    {
        axis = axis.Normalized;
        var sin = MathF.Sin(angle / 2);
        X = axis.X * sin;
        Y = axis.Y * sin;
        Z = axis.Z * sin;
        W = MathF.Cos(angle / 2);
    }

    public Quaternion Сonjugate => new(-X, -Y, -Z, W);
    public Quaternion Inverse
    {
        get
        {
            var q = Сonjugate;
            var sqr = LengthSquared;
            q.X /= sqr;
            q.Y /= sqr;
            q.Z /= sqr;
            q.W /= sqr;
            return q;
        }
    }

    private Vector3 Vector => new(X, Y, Z);
    public static Quaternion Identity => new(0, 0, 0, 1);

    public static Quaternion operator *(Quaternion a, Quaternion b)
    {
        var aVec = a.Vector;
        var bVec = b.Vector;
        var vec = a.W * bVec + b.W * aVec + Vector3.Cross(aVec, bVec);
        return new Quaternion(
            vec.X,
            vec.Y,
            vec.Z,
            a.W * b.W - Vector3.Dot(aVec, bVec)
        );
    }
    public static Vector3 operator *(Vector3 vec, Quaternion q)
    {
        var qVec = q.Vector;
        var c1 = vec * q.W * q.W;
        var c2 = 2 * q.W * Vector3.Cross(qVec, vec);
        var c3 = vec * qVec.LengthSquared - 2 * qVec * Vector3.Dot(qVec, vec);
        return c1 + c2 - c3;
    }
    public static Vector3 operator *(Quaternion b, Vector3 vec)
    {
        return vec * b;
    }
    
    public static Quaternion Exp(Quaternion q)
    {
        var exp = MathF.Exp(q.W);
        var len = q.Vector.Length;
        var f = MathF.Sin(len) * exp / len;
        return new Quaternion(
            q.X * f,
            q.Y * f,
            q.Z * f,
            MathF.Cos(len) * exp
        );
    }
    public static Quaternion Log(Quaternion q)
    {
        var qLen = q.Length;
        var vLen = q.Vector.Length;
        var f = MathF.Acos(q.W / qLen) / vLen;
        return new Quaternion(
            q.X * f,
            q.Y * f,
            q.Z * f,
            MathF.Log(qLen)
        );
    }
    public static Quaternion Pow(Quaternion q, float p)
    {
        var log = Log(q);
        log.X *= p;
        log.Y *= p;
        log.Z *= p;
        log.W *= p;
        return Exp(log);
    }
    public static Quaternion Lerp(Quaternion a, Quaternion b, float t)
    {
        return new Quaternion(
            MathUtils.Lerp(a.X, b.X, t),
            MathUtils.Lerp(a.Y, b.Y, t),
            MathUtils.Lerp(a.Z, b.Z, t),
            MathUtils.Lerp(a.W, b.W, t)
        );
    }
    public static Quaternion Slerp(Quaternion a, Quaternion b, float t)
    {
        return a * Pow(a.Inverse * b, t);
    }

    public override string ToString()
    {
        return $"({X:f4}, {Y:f4}, {Z:f4}, {W:f4})";
    }

    public bool Equals(Quaternion other)
    {
        return X.Equals(other.X) && Y.Equals(other.Y) && Z.Equals(other.Z) && W.Equals(other.W);
    }

    public override bool Equals(object? obj)
    {
        return obj is Quaternion other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y, Z, W);
    }
}