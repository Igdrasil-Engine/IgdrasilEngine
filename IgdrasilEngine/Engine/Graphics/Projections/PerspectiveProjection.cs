using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Graphics.Projections;

public class PerspectiveProjection : ICameraProjection
{
    public Matrix4x4 ComputeTransform(Box3 box)
    {
        var n2 = -2f * box.Min.Z;
        var fn2 = -n2 * box.Max.Z;
        
        var sum = box.Min + box.Max;
        var size = box.Size;

        sum.Z = -sum.Z;
        size.Z = -size.Z;
        return new Matrix4x4(
            n2 / size.X, 0,           sum.X / size.X,  0,
            0,           n2 / size.Y, sum.Y / size.Y,  0,
            0,           0,           -sum.Z / size.Z, -fn2 / size.Z,
            0,           0,           -1,              0
        );
    }
}