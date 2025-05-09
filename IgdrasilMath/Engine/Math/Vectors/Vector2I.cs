using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.Math.Vectors;

[StructLayout(LayoutKind.Sequential)]
public struct Vector2I : IEquatable<Vector2I>
{
    [SerializableField, ShowInInspector] public int X;
    [SerializableField, ShowInInspector] public int Y;
    
    /// <summary>
    /// Vector (0, 0)
    /// </summary>
    public static Vector2I Zero => new(0, 0);
    
    /// <summary>
    /// Vector (1, 0)
    /// </summary>
    public static Vector2I Right => new(1, 0);
    /// <summary>
    /// Vector (-1, 0)
    /// </summary>
    public static Vector2I Left => new(-1, 0);
    
    /// <summary>
    /// Vector (0, 1)
    /// </summary>
    public static Vector2I Up => new(0, 1);
    /// <summary>
    /// Vector (0, -1)
    /// </summary>
    public static Vector2I Down => new(0, -1);

    /// <summary>
    /// Vector (1, 1)
    /// </summary>
    public static Vector2I One => new(1, 1);

    public Vector2I(int x, int y)
    {
        X = x;
        Y = y;
    }
    public Vector2I(Vector2I original) : this(original.X, original.Y) { }
    
    public static Vector2I operator+(Vector2I a, Vector2I b)
    {
        return new Vector2I(
            a.X + b.X,
            a.Y + b.Y
        );
    }
    public static Vector2I operator-(Vector2I a, Vector2I b)
    {
        return new Vector2I(
            a.X - b.X,
            a.Y - b.Y
        );
    }
    public static Vector2I operator-(Vector2I vec)
    {
        return new Vector2I(
            -vec.X,
            -vec.Y
        );
    }
    public static Vector2I operator*(Vector2I a, Vector2I b)
    {
        return new Vector2I(
            a.X * b.X,
            a.Y * b.Y
        );
    }
    public static Vector2I operator*(Vector2I a, int b)
    {
        return new Vector2I(
            a.X * b,
            a.Y * b
        );
    }
    public static Vector2I operator*(int b, Vector2I a)
    {
        return a * b;
    }
    public static Vector2I operator/(Vector2I a, Vector2I b)
    {
        return new Vector2I(
            a.X / b.X,
            a.Y / b.Y
        );
    }
    public static Vector2I operator/(Vector2I a, int b)
    {
        return new Vector2I(
            a.X / b,
            a.Y / b
        );
    }
    
    public override string ToString()
    {
        return $"({X:f4}, {Y:f4})";
    }
    
    
    public static bool operator==(Vector2I a, Vector2I b)
    {
        return Equals(a, b);
    }

    public static bool operator !=(Vector2I a, Vector2I b)
    {
        return !(a == b);
    }

    public bool Equals(Vector2I other)
    {
        return X == other.X && Y == other.Y;
    }

    public override bool Equals(object? obj)
    {
        return obj is Vector2I other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }
    public static Vector2I Abs(Vector2I vec)
    {
        return new Vector2I(
            System.Math.Abs(vec.X),
            System.Math.Abs(vec.Y)
        );
    }
    public static Vector2I ComponentMin(Vector2I a, Vector2I b)
    {
        return new Vector2I(
            int.Min(a.X, b.X),
            int.Min(a.Y, b.Y)
        );
    }

    public static Vector2I ComponentMax(Vector2I a, Vector2I b)
    {
        return new Vector2I(
            int.Max(a.X, b.X),
            int.Max(a.Y, b.Y)
        );
    }
}