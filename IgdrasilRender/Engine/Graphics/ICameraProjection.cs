using IgdrasilEngine.Engine.Math.Boxes;
using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Graphics;

public interface ICameraProjection
{
    public FMatrix4x4 ComputeTransform(FBox3 box);
}