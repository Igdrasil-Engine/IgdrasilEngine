using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Lines;

public struct Line
{
    [SerializableField, ShowInInspector] public Vector2 Start;
    [SerializableField, ShowInInspector] public Vector2 End;

    public Line(Vector2 start, Vector2 end)
    {
        Start = start;
        End = end;
    }
}