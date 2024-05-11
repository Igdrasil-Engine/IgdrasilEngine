using IgdrasilEngine.Engine.Objects.Components;
using IgdrasilEngine.Engine.Render;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics;

public struct RenderState
{
    public float ZIndex;
    public Material? Material;
    public Matrix3 Transform;

    public RenderState(Material? material, Matrix3 transform, float ZIndex)
    {
        Material = material;
        Transform = transform;
        this.ZIndex = ZIndex;
    }

    public RenderState(RenderState state)
    {
        Material = state.Material;
        Transform = state.Transform;
        ZIndex = state.ZIndex;
    }
}