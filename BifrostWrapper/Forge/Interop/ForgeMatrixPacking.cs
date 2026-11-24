using IgdrasilEngine.Engine.Mathematics.Matrices;

namespace IgdrasilEngine.Engine.Bifrost.Forge.Interop;

internal static class ForgeMatrixPacking
{
    // IgdrasilMath stores rows but applies M*v. Native Forge needs the same mathematical matrix stored as columns.
    internal static FMatrix4x4 ToNative(in FMatrix4x4 matrix) => matrix.Transpose;
}
