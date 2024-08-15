using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEngine.Engine.Math.Vectors;

[Serializable]
public struct Vector2I
{
    [SerializableField] public int X;
    [SerializableField] public int Y;

    public Vector2I(int x, int y)
    {
        X = x;
        Y = y;
    }
    public Vector2I(Vector2I original) : this(original.X, original.Y) { }
    public override string ToString()
    {
        return $"({X:f4}, {Y:f4})";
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
}