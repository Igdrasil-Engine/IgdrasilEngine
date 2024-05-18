using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Drawables;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.Containing;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Render.Components;

public class SpriteRenderData : DrawableData
{
    [SerializableField] [EditInInspector] public Sprite? Sprite;
    public override IDrawable? GetDrawable()
    {
        return Sprite;
    }

    public override Box2 GetDrawableSize()
    {
        if (Sprite == null) return default;
        return Sprite.GetBounds();
    }

    public override Content Serialize(Container container)
    {
        throw new NotImplementedException();
    }

    public override object Deserialize(Content data, Container container)
    {
        throw new NotImplementedException();
    }
}