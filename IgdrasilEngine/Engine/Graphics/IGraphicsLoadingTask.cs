using IgdrasilEngine.Engine.Graphics.Core;

namespace IgdrasilEngine.Engine;

public interface IGraphicsLoadingTask
{
    public void Load();
    public void Unload();
}