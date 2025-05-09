using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.Math.Vectors;

[StructLayout(LayoutKind.Sequential)]
public struct Vector4I
{
    [SerializableField, ShowInInspector] public int X;
    [SerializableField, ShowInInspector] public int Y;
    [SerializableField, ShowInInspector] public int Z;
    [SerializableField, ShowInInspector] public int W;
    
    /// <summary>
    /// Vector (0, 0, 0, 0)
    /// </summary>
    public static Vector4I Zero => new(0, 0, 0, 0);
    
    /// <summary>
    /// Vector (1, 0, 0, 0)
    /// </summary>
    public static Vector4I Right => new(1, 0, 0, 0);
    /// <summary>
    /// Vector (-1, 0, 0, 0)
    /// </summary>
    public static Vector4I Left => new(-1, 0, 0, 0);
    
    /// <summary>
    /// Vector (0, 1, 0, 0)
    /// </summary>
    public static Vector4I Up => new(0, 1, 0, 0);
    /// <summary>
    /// Vector (0, -1, 0, 0)
    /// </summary>
    public static Vector4I Down => new(0, -1, 0, 0);
    
    /// <summary>
    /// Vector (0, 0, 1, 0)
    /// </summary>
    public static Vector4I Forward => new(0, 0, 1, 0);
    /// <summary>
    /// Vector (0, 0, -1, 0)
    /// </summary>
    public static Vector4I Back => new(0, 0, -1, 0);
    
    
    /// <summary>
    /// Vector (0, 0, 0, 1)
    /// </summary>
    public static Vector4I Ana => new(0, 0, 0, 1);
    /// <summary>
    /// Vector (0, 0, 0, -1)
    /// </summary>
    public static Vector4I Kata => new(0, 0, 0, -1);
    
    /// <summary>
    /// Vector (1, 1, 1, 1)
    /// </summary>
    public static Vector4I One => new(1, 1, 1, 1);
    
    public Vector4I(int x, int y, int z, int w)
    {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }
    public Vector4I(Vector4I original) : this(original.X, original.Y, original.Z, original.W) { }
    public override string ToString()
    {
        return $"({X:f4}, {Y:f4}, {Z:f4}, {W:f4})";
    }
    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y, Z, W);
    }
    public static Vector4I Abs(Vector4I vec)
    {
        return new Vector4I(
            System.Math.Abs(vec.X),
            System.Math.Abs(vec.Y),
            System.Math.Abs(vec.Z),
            System.Math.Abs(vec.W)
        );
    }
}