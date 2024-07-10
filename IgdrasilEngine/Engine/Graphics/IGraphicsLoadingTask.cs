using IgdrasilEngine.Engine.Graphics.Core;

namespace IgdrasilEngine.Engine;

public interface IGraphicsLoadingTask
{
    public void Load(IRenderContext context);
    public void Unload(IRenderContext context);
}