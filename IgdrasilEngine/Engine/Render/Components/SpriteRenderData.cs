using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Drawables;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;

namespace IgdrasilEngine.Engine.Render.Components;

public class SpriteRenderData : RenderData
{
    public override Entity? Entity { get; internal set; }
    [SerializableField, ShowInInspector] public Sprite? Sprite;

    public SpriteRenderData()
    {
        Material = new Material("DefaultSprite");
    }

    public override IDrawable? GetDrawable()
    {
        return Sprite;
    }

    public override Box2 GetDrawableSize()
    {
        return Sprite?.GetBounds() ?? default;
    }
}