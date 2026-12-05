using System.Runtime.InteropServices;
namespace IgdrasilEngine.Engine.Bifrost.Forge.Interop;
[StructLayout(LayoutKind.Sequential)] internal struct ForgeNativeInputEvent { public uint Type; public int Code; public int Action; public double X; public double Y; }
