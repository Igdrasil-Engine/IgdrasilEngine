using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;

namespace IgdrasilEngine.Engine.Render.Components;

public class SingleMaterialRenderData : RenderData
{
    public override Entity? Entity { get; protected set; }
    [SerializableField, ShowInInspector] public IDrawable? Drawable;
    [SerializableField, ShowInInspector]  public Material Material { get; set; } = new("Default");

    protected internal override Material?[] Materials => [Material];
    public override IDrawable? GetDrawable() => Drawable;

    public override Box2 GetDrawableSize() => Drawable?.GetBounds() ?? default;
}