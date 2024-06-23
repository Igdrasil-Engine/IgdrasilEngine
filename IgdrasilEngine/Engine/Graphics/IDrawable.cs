using Veldrid;

namespace IgdrasilEngine.Engine.Graphics;

public interface IDrawable
{
    public void Create(RenderContext context, ResourceFactory factory);

    public void Render(RenderContext context, CommandList commandList);

    public void Dispose(RenderContext context);
}