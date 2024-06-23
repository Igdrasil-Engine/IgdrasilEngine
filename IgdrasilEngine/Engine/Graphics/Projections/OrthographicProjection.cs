using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Graphics.Projections;

public class OrthographicProjection : ICameraProjection
{
    public Matrix4x4 ComputeTransform(Box3 box)
    {
        var sum = box.Min + box.Max;
        var size = box.Size;
        return new Matrix4x4(
            2f / size.X, 0,           0,           -sum.X / size.X,
            0,           2f / size.Y, 0,           -sum.Y / size.Y,
            0,           0,           2f / size.Z, -sum.Z / size.Z,
            0,           0,           0,           1
        );
    }
    public Matrix4x4 ComputeTransformInverse(Box3 box)
    {
        var sum = box.Min + box.Max;
        var size = box.Size;
        return new Matrix4x4(
            size.X * 0.5f, 0,             0,              sum.X * 0.5f,
            0,             size.Y * 0.5f, 0,              sum.Y * 0.5f,
            0,             0,             size.Z * 0.5f,  sum.Z * 0.5f,
            0,             0,             0,              1
        );
    }
}