using IgdrasilEngine.Engine.Bifrost.Window;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Bifrost.Core;

public interface IRenderBackend
{
    string Name { get; }
    SupportedRenderFeatures Features { get; }
    // ReSharper disable once InconsistentNaming
    GraphicsAPI WindowGraphicsAPI { get; }
    
    ILogicalDevice? LogicalDevice { get; }
    
    void Load(LoadProperties properties);
    void Unload();

}