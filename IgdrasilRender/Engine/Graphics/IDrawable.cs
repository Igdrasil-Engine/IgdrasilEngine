using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Boxes;

namespace IgdrasilEngine.Engine.Graphics;

public interface IDrawable
{
    public void Create();

    public void Draw(Viewport viewport, RenderState state);
    public FBox3 GetBounds();

    public void Dispose();
}