using IgdrasilEngine.Engine.Bifrost.Forge.Interop;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
namespace IgdrasilEngine.Engine.Bifrost.Forge;
/// <summary>One immutable GPU instance: transform, tint and atlas UV transform.</summary>
public readonly record struct ForgeInstance(FMatrix4x4 Transform, FVector4 Color, ForgeUvTransform UvTransform)
{ internal ForgeNativeInstance ToNative() => new(ForgeMatrixPacking.ToNative(Transform), Color, UvTransform.ToNative()); }
