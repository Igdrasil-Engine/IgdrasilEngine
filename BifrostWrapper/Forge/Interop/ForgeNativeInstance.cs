using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using System.Runtime.InteropServices;
namespace IgdrasilEngine.Engine.Bifrost.Forge.Interop;
[StructLayout(LayoutKind.Sequential)] internal struct ForgeNativeInstance(FMatrix4x4 model, FVector4 color, FVector4 uvTransform) { public FMatrix4x4 Model = model; public FVector4 Color = color; public FVector4 UvTransform = uvTransform; }
