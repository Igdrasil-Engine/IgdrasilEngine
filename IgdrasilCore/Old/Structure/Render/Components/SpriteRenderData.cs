using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Drawables;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.Containing;
using IgdrasilEngine.Engine.Materials;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Render.Components;

public class SpriteRenderData : DrawableData
{
    [SerializableField] [EditInInspector] public Sprite? Sprite;

    public SpriteRenderData()
    {
        Material = new UnlitSpriteMaterial();
    }

    public override IDrawable? GetDrawable()
    {
        return Sprite;
    }

    public override Box2 GetDrawableSize()
    {
        return Sprite?.GetBounds() ?? default;
    }

    public override Content Serialize(Container container)
    {
        var content = new Content(GetType(), GUID);
        if (Sprite != null) 
            content.Links.Add("Sprite", container.AddContent(Sprite));
        return content;
    }

    public override object Deserialize(Content data, Container container)
    {
        var spriteRenderData = new SpriteRenderData
        {
            Sprite = null,
            GUID = data.GUID
        };
        if (!data.Links.TryGetValue("Sprite", out var guid) || !guid.HasValue)
            throw new IOException("SpriteRenderData parsing error! Sprite value is incorrect!");
        if (container.GetObjectByGUID(guid.Value) is Sprite sprite)
            spriteRenderData.Sprite = sprite;

        return spriteRenderData;
    }
}