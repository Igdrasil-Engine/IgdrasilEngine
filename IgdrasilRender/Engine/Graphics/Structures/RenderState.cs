using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public struct RenderState(Matrix3x3 transform, float zIndex, Material?[] materials)
{
    public readonly float ZIndex = zIndex;
    public Matrix3x3 Transform = transform;
    public readonly Material?[] Materials = materials;

    public RenderState(RenderState state, Material?[]  materials) : this(state.Transform, state.ZIndex, materials)
    {
    }
}