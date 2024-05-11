using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Objects.Components;

namespace IgdrasilEngine.Engine.Render.Components;

public abstract class DrawableData : Component, IComparable<DrawableData>
{
    [EditInInspector] public float ZIndex;
    [EditInInspector] public Material? Material = null;
    [EditInInspector] public Texture? Texture = null;
    [EditInInspector] public BlendMode BlendMode = BlendMode.Alpha;

    public abstract Drawable? GetDrawable();
    public abstract FloatRect GetDrawableSize();

    public RenderStates RenderStates => new(
        BlendMode,
        Transform.Identity,
        Texture,
        Material?.GetShader()
    );

    public int CompareTo(DrawableData? other)
    {
        return other == null ? 0 : ZIndex.CompareTo(other.ZIndex);
    }
}