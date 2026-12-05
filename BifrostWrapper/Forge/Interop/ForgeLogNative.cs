using System.Runtime.InteropServices;

namespace IgdrasilEngine.Engine.Bifrost.Forge.Interop;

internal static class ForgeLogNative
{
    [DllImport("Bifrost", EntryPoint = "bfSetLogCallback", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    internal static extern void SetCallback(ForgeLogCallback callback, nint userData);
    [DllImport("Bifrost", EntryPoint = "bfClearLogCallback", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    internal static extern void ClearCallback();
}
