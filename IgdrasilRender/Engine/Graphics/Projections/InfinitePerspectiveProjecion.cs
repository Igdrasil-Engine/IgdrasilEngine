using IgdrasilEngine.Engine.Math.Boxes;
using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Graphics.Projections;

public class InfinitePerspectiveProjection : ICameraProjection
{
    public FMatrix4x4 ComputeTransform(FBox3 box)
    {
        var n2 = -2f * box.Min.Z;
        
        var sum = box.Min + box.Max;
        var size = box.Size;
        
        sum.Z = -sum.Z;
        size.Z = -size.Z;
        return new FMatrix4x4(
            n2 / size.X, 0,           sum.X / size.X,  0,
            0,           n2 / size.Y, sum.Y / size.Y,  0,
            0,           0,           -1,              -n2,
            0,           0,           -1,              0
        );
    }
}