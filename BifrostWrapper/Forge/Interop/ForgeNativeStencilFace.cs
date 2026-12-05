using System.Runtime.InteropServices;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

namespace IgdrasilEngine.Engine.Bifrost.Forge.Interop;

[StructLayout(LayoutKind.Sequential)]
internal struct ForgeNativeStencilFace
{
    internal uint Fail, Pass, DepthFail, Compare, ReadMask, WriteMask, Reference;
    internal static ForgeNativeStencilFace From(ShaderStencilState value) => new()
    {
        Fail = (uint)value.Fail, Pass = (uint)value.Pass, DepthFail = (uint)value.DepthFail, Compare = (uint)value.Compare,
        ReadMask = value.ReadMask, WriteMask = value.WriteMask, Reference = value.Reference
    };
}
