using System.Runtime.InteropServices;

namespace IgdrasilEngine.Engine.Bifrost.Forge.Interop;

[StructLayout(LayoutKind.Sequential)]
internal readonly struct ForgeNativeString
{
    internal readonly nint Data;
    internal readonly ulong Length;
    internal string Copy() => Data == 0 ? string.Empty : Marshal.PtrToStringUTF8(Data, checked((int)Length)) ?? string.Empty;
}
