using IgdrasilEngine.Engine.Mathematics.Vectors;
using System.Runtime.InteropServices;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Forge's 32-byte position/UV/normal vertex contract.</summary>
[StructLayout(LayoutKind.Sequential)]
public struct ForgeVertex(FVector3 position, FVector2 uv, FVector3 normal)
{
    /// <summary>Object-space position, at byte offset 0.</summary>
    public FVector3 Position = position;
    /// <summary>Texture coordinates, at byte offset 12.</summary>
    public FVector2 UV = uv;
    /// <summary>Object-space normal, at byte offset 20.</summary>
    public FVector3 Normal = normal;
}
