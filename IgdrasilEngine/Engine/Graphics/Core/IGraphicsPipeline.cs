using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Graphics.Core;

public interface IGraphicsPipeline
{
    public IRenderContext Context { get; }
    public void OnLoad(GameWindow window);
    public void OnRender(float delta);
    public void Cleanup();
    void OnInit(ref Silk.NET.Windowing.WindowOptions options);
}