using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Drawables;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;

namespace IgdrasilEngine.Engine.Render.Components;

public class SpriteRenderData : RenderData
{
    [SerializableField] [EditInInspector] public Sprite? Sprite;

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