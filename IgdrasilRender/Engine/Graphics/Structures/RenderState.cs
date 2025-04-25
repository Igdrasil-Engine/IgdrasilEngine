using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public struct RenderState(Matrix4x4 transform, Material?[] materials)
{
    public Matrix4x4 Transform = transform;
    public readonly Material?[] Materials = materials;

    public RenderState(RenderState state, Material?[]  materials) : this(state.Transform, materials)
    {
    }
}