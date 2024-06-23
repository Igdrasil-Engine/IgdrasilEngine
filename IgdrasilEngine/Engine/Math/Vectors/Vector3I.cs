using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEngine.Engine.Math.Vectors;

[Serializable]
public struct Vector3I
{
    [SerializableField] public int X;
    [SerializableField] public int Y;
    [SerializableField] public int Z;
    
    public Vector3I(int x, int y, int z)
    {
        X = x;
        Y = y;
        Z = z;
    }
    public override string ToString()
    {
        return $"({X:f4}, {Y:f4}, {Z:f4})";
    }
}