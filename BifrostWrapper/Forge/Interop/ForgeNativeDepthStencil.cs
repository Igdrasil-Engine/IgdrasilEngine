using System.Runtime.InteropServices;

namespace IgdrasilEngine.Engine.Bifrost.Forge.Interop;

[StructLayout(LayoutKind.Sequential)]
internal struct ForgeNativeDepthStencil
{
    internal uint DepthTest, DepthWrite, DepthCompare, StencilTest;
    internal ForgeNativeStencilFace Front, Back;
    internal uint DepthBoundsTest;
    internal float MinDepthBounds, MaxDepthBounds;
    internal uint UsesDepthTexture;
    internal static ForgeNativeDepthStencil From(ForgeMaterialOptions value)
    {
        value.Validate();
        return new ForgeNativeDepthStencil
        {
            DepthTest = value.DepthTest ? 1u : 0u, DepthWrite = value.DepthWrite ? 1u : 0u, DepthCompare = (uint)value.DepthCompare,
            StencilTest = value.StencilTest ? 1u : 0u, Front = ForgeNativeStencilFace.From(value.StencilFront), Back = ForgeNativeStencilFace.From(value.StencilBack),
            DepthBoundsTest = value.DepthBoundsTest ? 1u : 0u, MinDepthBounds = value.MinDepthBounds, MaxDepthBounds = value.MaxDepthBounds,
            UsesDepthTexture = value.UsesDepthTexture ? 1u : 0u
        };
    }
}
