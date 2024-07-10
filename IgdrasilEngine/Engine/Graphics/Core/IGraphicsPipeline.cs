namespace IgdrasilEngine.Engine.Graphics.Core;

public interface IGraphicsPipeline
{
    public void OnLoad(GameWindow window);
    public void OnRender(float delta);
    public void Cleanup();
}