using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;

namespace IgdrasilEngine.Engine.Graphics;

public interface IDrawable
{
    public void Create();

    public void Draw(Viewport viewport, RenderState state);
    public Box2 GetBounds();

    public void Dispose();
}