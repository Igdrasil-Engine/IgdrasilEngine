using System.Runtime.InteropServices;

namespace IgdrasilEngine.Engine.Bifrost.Forge.Interop;

[StructLayout(LayoutKind.Sequential)]
internal struct ForgeNativePassOptions
{
    internal uint ColorLoad, DepthLoad, StencilLoad, ColorStore, DepthStore, StencilStore;
    internal float ClearDepth;
    internal uint ClearStencil;
    internal static ForgeNativePassOptions From(ForgeRenderPassOptions value)
    {
        value.Validate();
        return new ForgeNativePassOptions
        {
            ColorLoad = (uint)value.ColorLoad, DepthLoad = (uint)value.DepthLoad, StencilLoad = (uint)value.StencilLoad,
            ColorStore = (uint)value.ColorStore, DepthStore = (uint)value.DepthStore, StencilStore = (uint)value.StencilStore,
            ClearDepth = value.ClearDepth, ClearStencil = value.ClearStencil
        };
    }
}
