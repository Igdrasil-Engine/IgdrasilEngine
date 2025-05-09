using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Lines;

[StructLayout(LayoutKind.Sequential)]
public struct Line2
{
    [SerializableField, ShowInInspector] public Vector2 Start;
    [SerializableField, ShowInInspector] public Vector2 End;

    public Line2(Vector2 start, Vector2 end)
    {
        Start = start;
        End = end;
    }
}