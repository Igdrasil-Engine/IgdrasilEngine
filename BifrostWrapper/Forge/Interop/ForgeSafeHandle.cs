using Microsoft.Win32.SafeHandles;

namespace IgdrasilEngine.Engine.Bifrost.Forge.Interop;

internal sealed class ForgeSafeHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    internal ForgeSafeHandle(ulong value) : base(true) => SetHandle(unchecked((nint)(long)value));

    protected override bool ReleaseHandle()
    {
        try { ForgeNative.Release(unchecked((ulong)handle.ToInt64())); return true; }
        catch { return false; } // Finalizers must never propagate a native-loader failure.
    }
}
