using Silk.NET.Vulkan;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Graphics.Core.Interfaces.Vulkan;

public class VulkanPipeline : IGraphicsPipeline
{
    private Vk _vk;

    public void OnLoad(IWindow window)
    {
        _vk = Vk.GetApi();
    }

    public void OnLoad(GameWindow window)
    {
        throw new NotImplementedException();
    }

    public void OnRender(double delta)
    {
        
    }

    public void Cleanup()
    {
        _vk.Dispose();
    }
}