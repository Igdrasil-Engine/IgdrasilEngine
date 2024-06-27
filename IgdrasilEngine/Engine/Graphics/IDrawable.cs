using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Core.Interfaces;
using IgdrasilEngine.Engine.Graphics.Interfaces;

namespace IgdrasilEngine.Engine.Graphics;

public interface IDrawable
{
    public void Create(IRenderContext context);

    public void Render(IRenderContext context);

    public void Dispose(IRenderContext context);
}