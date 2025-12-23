using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Boxes;

namespace IgdrasilEngine.Engine.Render.Components;

public abstract class RenderData : Component, IComparable<RenderData>
{
    public RenderLayer Layer { get; set; } = RenderLayer.Default;
    protected internal abstract Material?[] Materials { get; }
    
    public abstract IDrawable? GetDrawable();
    public abstract FBox3 GetDrawableSize();
    public int CompareTo(RenderData? other)
    {
        return other == null ? 0 : 111;
    } // TODO: Fix z ordering
}