using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using SFML.Graphics;

namespace IgdrasilEngine.Engine.Components.Render;

public class DrawableData : Component, IComparable<DrawableData>
{
    [EditInInspector] public float ZIndex;
    [EditInInspector] public Drawable Drawable;
    [EditInInspector] public RenderStates RenderStates;
    

    public int CompareTo(DrawableData? other)
    {
        return other == null ? 0 : ZIndex.CompareTo(other.ZIndex);
    }
}