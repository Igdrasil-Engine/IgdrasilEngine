using System.Runtime.InteropServices;
using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Graphics.Advanced;


[StructLayout(LayoutKind.Sequential)]
public struct Geometry
{
    public FMatrix4x4 Transform;
    public uint Type; 
    public uint MaterialId;
    public uint PropertyStartIndex;
    public uint PhaseId;
    public unsafe fixed byte Name[48];
}