using Silk.NET.Vulkan;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan;

public class VulkanPipeline : IGraphicsPipeline
{
    public string Name => "Vulkan";
    public GraphicsAPI WindowGraphicsAPI => GraphicsAPI.DefaultVulkan;

    private Vk? _vk;
    
    public void Load(GameWindow window)
    {
        _vk = Vk.GetApi();
    }
    
    public void Unload()
    {
        
        _vk?.Dispose();
        _vk = null;
    }
}