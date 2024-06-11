using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shading;
using IgdrasilEngine.Engine.Render;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics.StateProcessors;

public struct RenderState
{
    public float ZIndex;
    public Material? Material;
    public Matrix3 Transform;
    public BlendingFactor BaseBlend;
    public BlendingFactor DrawableBlend;

    public RenderState(Material? material, Matrix3 transform, float ZIndex, BlendingFactor baseBlend, BlendingFactor drawableBlend)
    {
        Material = material;
        Transform = transform;
        this.ZIndex = ZIndex;
        BaseBlend = baseBlend;
        DrawableBlend = drawableBlend;
    }

    public RenderState(RenderState state)
    {
        Material = state.Material;
        Transform = state.Transform;
        ZIndex = state.ZIndex;
        BaseBlend = state.BaseBlend;
        DrawableBlend = state.DrawableBlend;
    }
}