using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;

namespace IgdrasilEngine.Engine.Graphics;

public interface IDrawable
{
    public void Create(IRenderContext context);

    public void Draw(IRenderContext context, IViewport viewport, RenderState state);

    public void Dispose(IRenderContext context);
}