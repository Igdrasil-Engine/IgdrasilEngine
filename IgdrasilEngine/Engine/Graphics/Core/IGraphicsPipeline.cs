using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Graphics.Core;

public interface IGraphicsPipeline
{
    public void OnLoad(GameWindow window);
    public void OnRender(double delta);
    public void Cleanup();
}