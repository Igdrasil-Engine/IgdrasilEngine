using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using SFML.Graphics;
using SFML.System;

namespace IgdrasilEngine.Engine.Components.Render;

public abstract class DrawableData : Component, IComparable<DrawableData>
{
    [EditInInspector] public float ZIndex;
    [EditInInspector] public RenderStates RenderStates;

    public abstract Drawable? GetDrawable();
    public abstract Vector2f GetDrawableSize();

    public int CompareTo(DrawableData? other)
    {
        return other == null ? 0 : ZIndex.CompareTo(other.ZIndex);
    }
}