using IgdrasilEngine.Engine.Math.Boxes;
using IgdrasilEngine.Engine.Math.Matrices;


namespace IgdrasilEngine.Engine.Graphics.Projections;

public class OrthographicProjection : ICameraProjection
{
    public FMatrix4x4 ComputeTransform(FBox3 box)
    {
        var sum = box.Min + box.Max;
        var size = box.Size;
        return new FMatrix4x4(
            2f / size.X, 0,           0,           -sum.X / size.X,
            0,           2f / size.Y, 0,           sum.Y / size.Y,
            0,           0,           2f / size.Z, -sum.Z / size.Z,
            0,           0,           0,           1
        );
    }
}