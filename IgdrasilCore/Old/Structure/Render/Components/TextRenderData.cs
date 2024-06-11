using System.Drawing;
using System.Net.Mime;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Drawables;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.Containing;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Render.Components;

public class TextRenderData : DrawableData
{
    public readonly Text Text = new();
    
    public override IDrawable GetDrawable()
    {
        return Text;
    }
    
    public override Box2 GetDrawableSize()
    {
        return Text.GetBounds();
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