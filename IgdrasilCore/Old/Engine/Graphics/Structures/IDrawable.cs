using IgdrasilEngine.Engine.Graphics.StateProcessors;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public interface IDrawable
{
    public void Draw(RenderContext context, RenderState state);
    public Box2 GetBounds();
}