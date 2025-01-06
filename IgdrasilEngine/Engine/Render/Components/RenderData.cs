using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;

namespace IgdrasilEngine.Engine.Render.Components;

public abstract class RenderData : Component, IComparable<RenderData>
{
    [SerializableField, ShowInInspector] public float ZIndex;
    [SerializableField, ShowInInspector] public Material? Material = null;
    
    public abstract IDrawable? GetDrawable();
    public abstract Box2 GetDrawableSize();
    public int CompareTo(RenderData? other)
    {
        return other == null ? 0 : ZIndex.CompareTo(other.ZIndex);
    }
}