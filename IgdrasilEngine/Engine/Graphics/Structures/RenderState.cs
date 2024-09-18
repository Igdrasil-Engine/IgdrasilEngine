using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public struct RenderState
{
    public float ZIndex;
    public Matrix3x3 Transform;
    public Material? Material;

    public RenderState(Matrix3x3 transform, float zIndex, Material? material)
    {
        Transform = transform;
        ZIndex = zIndex;
        Material = material;
    }

    public RenderState(RenderState state, Material? material)
    {
        Material = material;
        Transform = state.Transform;
        ZIndex = state.ZIndex;
    }
}