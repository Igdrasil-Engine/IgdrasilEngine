using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Bifrost;

public interface IGraphicsPipeline
{
    string Name { get; }
    // ReSharper disable once InconsistentNaming
    GraphicsAPI WindowGraphicsAPI { get; }
    void Load(GameWindow window);
    void Unload();

}