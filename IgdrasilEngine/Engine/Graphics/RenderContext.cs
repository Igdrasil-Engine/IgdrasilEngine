using Veldrid;
using Veldrid.StartupUtilities;

namespace IgdrasilEngine.Engine.Graphics;

public abstract class RenderContext
{
    public abstract void Create();
    public abstract void Render(CommandList commandList);
    public abstract void Dispose();
}