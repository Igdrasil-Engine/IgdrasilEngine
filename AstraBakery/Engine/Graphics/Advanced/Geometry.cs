using System.Runtime.InteropServices;
using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Graphics.Advanced;


[StructLayout(LayoutKind.Sequential)]
public struct Geometry
{
    public Matrix4x4 Transform;
    /// <summary>
    /// 0 - Sphere
    /// 1 - Cube
    /// 2 - Plane
    /// 3 - Triangle
    /// 4 - Cylinder
    /// </summary>
    public uint Type; 
    public uint MaterialId;
    public uint PropertyStartIndex;
    public unsafe fixed byte Name[52];
}