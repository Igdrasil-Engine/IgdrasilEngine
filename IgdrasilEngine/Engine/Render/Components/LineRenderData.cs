using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Drawables;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;

namespace IgdrasilEngine.Engine.Render.Components;

public class LineRenderData : RenderData
{
    public override Entity? Entity { get; internal set; }
    [SerializableField] [ShowInInspector] public LineDrawable? Drawable;

    public LineRenderData()
    {
        Material = new Material("Unlit/Line");
    }

    public override IDrawable? GetDrawable()
    {
        return Drawable;
    }

    public override Box2 GetDrawableSize()
    {
        return Drawable?.GetBounds() ?? default;
    }
}