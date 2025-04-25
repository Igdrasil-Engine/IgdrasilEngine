using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;

namespace IgdrasilEngine.Engine.Render.Components;

public abstract class RenderData : Component, IComparable<RenderData>
{
    protected internal abstract Material?[] Materials { get; }
    
    public abstract IDrawable? GetDrawable();
    public abstract Box3 GetDrawableSize();
    public int CompareTo(RenderData? other)
    {
        return other == null ? 0 : 111; // TODO: Fix z ordering
    }
}