using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Lines;

[StructLayout(LayoutKind.Sequential)]
public struct Line3
{
    [SerializableField, ShowInInspector] public Vector3 Start;
    [SerializableField, ShowInInspector] public Vector3 End;

    public Line3(Vector3 start, Vector3 end)
    {
        Start = start;
        End = end;
    }
}