using System.Runtime.InteropServices;

namespace IgdrasilEngine.Engine.Bifrost.Forge.Interop;

[StructLayout(LayoutKind.Sequential)]
internal readonly struct ForgeNativeLogMessage
{
    internal readonly ForgeLogLevel Level;
    internal readonly ForgeNativeString Category;
    internal readonly ForgeNativeString Message;
    internal readonly ForgeNativeString File;
    internal readonly uint Line;
}
