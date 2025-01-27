using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Drawables;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;

namespace IgdrasilEngine.Engine.Render.Components;

public class TextRenderData : RenderData
{
    public override Entity? Entity { get; internal set; }
    [SerializableField, ShowInInspector] public TextDrawable? Text;

    public TextRenderData()
    {
        Material = new Material("DefaultText");
    }

    public override IDrawable? GetDrawable() => Text;

    public override Box2 GetDrawableSize() => Text?.GetBounds() ?? default;
}