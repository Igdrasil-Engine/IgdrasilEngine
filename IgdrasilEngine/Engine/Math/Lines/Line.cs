using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Lines;

public struct Line
{
    [SerializableField] public Vector2 Start;
    [SerializableField] public Vector2 End;

    public Line(Vector2 start, Vector2 end)
    {
        Start = start;
        End = end;
    }
}