using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Lines;

[StructLayout(LayoutKind.Sequential)]
public struct Ray2
{
    [SerializableField, ShowInInspector] public Vector2 Origin;
    [SerializableField, ShowInInspector] public Vector2 Direction;
    [SerializableField, ShowInInspector] public float Length;

    public Ray2(Vector2 origin, Vector2 direction, float length = float.PositiveInfinity)
    {
        Origin = origin;
        Direction = direction;
        Length = length;
    }
}