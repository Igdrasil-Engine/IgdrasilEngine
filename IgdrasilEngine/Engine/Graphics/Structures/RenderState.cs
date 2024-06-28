using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public struct RenderState
{
    public float ZIndex;
    public Matrix3x3 Transform;

    public RenderState(Matrix3x3 transform, float zIndex)
    {
        Transform = transform;
        ZIndex = zIndex;
    }

    public RenderState(RenderState state)
    {
        Transform = state.Transform;
        ZIndex = state.ZIndex;
    }
}