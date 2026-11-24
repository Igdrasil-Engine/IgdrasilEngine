using System.Runtime.InteropServices;

namespace IgdrasilEngine.Engine.Bifrost.Forge.Interop;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate void ForgeLogCallback(in ForgeNativeLogMessage message, nint userData);
