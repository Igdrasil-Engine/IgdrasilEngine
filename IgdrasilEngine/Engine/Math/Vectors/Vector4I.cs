using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEngine.Engine.Math.Vectors;

[Serializable]
public struct Vector4I
{
    [SerializableField] public int X;
    [SerializableField] public int Y;
    [SerializableField] public int Z;
    [SerializableField] public int W;
    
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