using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics;

namespace IgdrasilEngine.Engine.Render.Components;

public class SpriteRenderData : DrawableData
{
    [EditInInspector] public Sprite? Sprite;
    public override IDrawable? GetDrawable()
    {
        return Sprite;
    }

    public override FloatRect GetDrawableSize()
    {
        if (Sprite == null) return default;
        var textureSize = Sprite.Texture.Size;
        return new FloatRect(0, 0,
            textureSize.X * Sprite.Scale.X,
            textureSize.Y * Sprite.Scale.Y
        );
    }
}