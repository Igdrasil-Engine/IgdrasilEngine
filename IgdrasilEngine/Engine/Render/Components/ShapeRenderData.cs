using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Drawables;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.Containing;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Render.Components;

public class ShapeRenderData : DrawableData
{
    [SerializableField] [EditInInspector] public Shape? Shape = null;
    public override IDrawable? GetDrawable()
    {
        return Shape;
    }

    public override Box2 GetDrawableSize()
    {
        if (Shape == null) return default;
        return Shape.GetBounds();
    }

    public override Content Serialize(Container container)
    {
        return container.SerializeClass(this, GUID);
    }

    public override object Deserialize(Content data, Container container)
    {
        throw new NotImplementedException();
    }
}