using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.Math.Vectors;

[StructLayout(LayoutKind.Sequential)]
public struct Vector3I
{
    [SerializableField, ShowInInspector] public int X;
    [SerializableField, ShowInInspector] public int Y;
    [SerializableField, ShowInInspector] public int Z;
    
    /// <summary>
    /// Vector (0, 0, 0)
    /// </summary>
    public static Vector3I Zero => new(0, 0, 0);
    
    /// <summary>
    /// Vector (1, 0, 0)
    /// </summary>
    public static Vector3I Right => new(1, 0, 0);
    /// <summary>
    /// Vector (-1, 0, 0)
    /// </summary>
    public static Vector3I Left => new(-1, 0, 0);
    
    /// <summary>
    /// Vector (0, 1, 0)
    /// </summary>
    public static Vector3I Up => new(0, 1, 0);
    /// <summary>
    /// Vector (0, -1, 0)
    /// </summary>
    public static Vector3I Down => new(0, -1, 0);
    
    /// <summary>
    /// Vector (0, 0, 1)
    /// </summary>
    public static Vector3I Forward => new(0, 0, 1);
    /// <summary>
    /// Vector (0, 0, -1)
    /// </summary>
    public static Vector3I Back => new(0, 0, -1);
    
    /// <summary>
    /// Vector (1, 1, 1)
    /// </summary>
    public static Vector3I One => new(1, 1, 1);
    
    public Vector3I(int x, int y, int z)
    {
        X = x;
        Y = y;
        Z = z;
    }
    public Vector3I(Vector3I original) : this(original.X, original.Y, original.Z) { }
    public static Vector3I operator+(Vector3I a, Vector3I b)
    {
        return new Vector3I(
            a.X + b.X,
            a.Y + b.Y,
            a.Z + b.Z
        );
    }
    public static Vector3I operator-(Vector3I a, Vector3I b)
    {
        return new Vector3I(
            a.X - b.X,
            a.Y - b.Y,
            a.Z - b.Z
        );
    }
    public static Vector3I operator-(Vector3I vec)
    {
        return new Vector3I(
            -vec.X,
            -vec.Y,
            -vec.Z
        );
    }
    public static Vector3I operator*(Vector3I a, Vector3I b)
    {
        return new Vector3I(
            a.X * b.X,
            a.Y * b.Y,
            a.Z * b.Z
        );
    }
    public static Vector3I operator*(Vector3I a, int b)
    {
        return new Vector3I(
            a.X * b,
            a.Y * b,
            a.Z * b
        );
    }
    public static Vector3I operator*(int b, Vector3I a)
    {
        return a * b;
    }
    public static Vector3I operator/(Vector3I a, Vector3I b)
    {
        return new Vector3I(
            a.X / b.X,
            a.Y / b.Y,
            a.Z / b.Z
        );
    }
    public static Vector3I operator/(Vector3I a, int b)
    {
        return new Vector3I(
            a.X / b,
            a.Y / b,
            a.Z / b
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
    public static Vector3I Abs(Vector3I vec)
    {
        return new Vector3I(
            System.Math.Abs(vec.X),
            System.Math.Abs(vec.Y),
            System.Math.Abs(vec.Z)
        );
    }
}