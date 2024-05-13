using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Render;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics.StateProcessors;

public struct RenderState
{
    public float ZIndex;
    public Material? Material;
    public Matrix3 Transform;
    public BlendingFactor BaseBlend = BlendingFactor.SrcAlpha;
    public BlendingFactor DrawableBlend = BlendingFactor.OneMinusSrcAlpha;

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