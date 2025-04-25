using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;

namespace IgdrasilEngine.Engine.Graphics;

public interface IDrawable
{
    public void Create();

    public void Draw(Viewport viewport, RenderState state);
    public Box3 GetBounds();

    public void Dispose();
}