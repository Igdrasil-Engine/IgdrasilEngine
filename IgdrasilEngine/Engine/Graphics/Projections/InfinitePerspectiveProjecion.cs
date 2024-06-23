using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Graphics.Projections;

public class InfinitePerspectiveProjection : ICameraProjection
{
    public Matrix4x4 ComputeTransform(Box3 box)
    {
        var n2 = -2f * box.Min.Z;
        
        var sum = box.Min + box.Max;
        var size = box.Size;
        
        sum.Z = -sum.Z;
        size.Z = -size.Z;
        return new Matrix4x4(
            n2 / size.X, 0,           sum.X / size.X,  0,
            0,           n2 / size.Y, sum.Y / size.Y,  0,
            0,           0,           -1,              -n2,
            0,           0,           -1,              0
        );
    }
    public Matrix4x4 ComputeTransformInverse(Box3 box)
    {
        var n2 = -0.5f / box.Min.Z;
        
        var sum = box.Min + box.Max;
        var size = box.Size;
        
        sum.Z = -sum.Z;
        size.Z = -size.Z;
        return new Matrix4x4(
            size.X * n2, 0,             0,   sum.X * n2,
            0,             size.Y * n2, 0,   sum.Y * n2,
            0,             0,           0,   -1,
            0,             0,           -n2, n2
        );
    }
}