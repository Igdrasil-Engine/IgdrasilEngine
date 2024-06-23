using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Graphics;

public interface ICameraProjection
{
    public Matrix4x4 ComputeTransform(Box3 box);
    public Matrix4x4 ComputeTransformInverse(Box3 box);
}