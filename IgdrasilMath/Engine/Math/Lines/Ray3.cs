using System.Runtime.InteropServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Lines;

[StructLayout(LayoutKind.Sequential)]
public struct Ray3
{
    [SerializableField, ShowInInspector] public Vector3 Origin;
    [SerializableField, ShowInInspector] public Vector3 Direction;
    [SerializableField, ShowInInspector] public float Length;

    public Ray3(Vector3 origin, Vector3 direction, float length = float.PositiveInfinity)
    {
        Origin = origin;
        Direction = direction;
        Length = length;
    }
}