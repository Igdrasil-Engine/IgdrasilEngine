using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Drawables;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Render.Components;

public class SpriteRenderData : DrawableData
{
    [EditInInspector] public Sprite? Sprite;
    public override IDrawable? GetDrawable()
    {
        return Sprite;
    }

    public override Box2 GetDrawableSize()
    {
        if (Sprite == null) return default;
        return Sprite.GetBounds();
    }
}