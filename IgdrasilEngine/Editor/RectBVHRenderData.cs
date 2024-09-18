using IgdrasilEngine.Editor.Drawables;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.BVH.Rect;

namespace IgdrasilEngine.Editor;

public class RectBVHRenderData<T> : RenderData where T : RectBVH2DTransform<T>
{
    public override Entity? Entity { get; internal set; }
    public RectBVHDrawable<T>? Drawable;

    public RectBVHRenderData()
    {
        Material = new Material("DefaultOutline");
    }
    public override IDrawable? GetDrawable()
    {
        return Drawable;
    }

    public override Box2 GetDrawableSize()
    {
        return Drawable?.GetBounds() ?? default;
    }
}