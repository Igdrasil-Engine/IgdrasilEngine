using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using SFML.Graphics;
using SFML.System;

namespace IgdrasilEngine.Engine.Components.Render;

public class SpriteRenderData : DrawableData
{
    [EditInInspector] public Sprite? Sprite;
    public override Drawable? GetDrawable()
    {
        return Sprite;
    }

    public override Vector2f GetDrawableSize()
    {
        if (Sprite == null) return default;
        var textureSize = Sprite.Texture.Size;
        return new Vector2f(
            textureSize.X * Sprite.Scale.X,
            textureSize.Y * Sprite.Scale.Y
        );
    }
}