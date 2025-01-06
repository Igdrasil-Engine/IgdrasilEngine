using Silk.NET.Vulkan;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Graphics.Core.Interfaces.Vulkan;

public class VulkanPipeline : IGraphicsPipeline
{
    private readonly List<GraphicsLoadingTask> _loaders;
    private Vk _vk;

    public VulkanPipeline(List<GraphicsLoadingTask> loaders)
    {
        _loaders = loaders;
    }

    public void OnInit(ref Silk.NET.Windowing.WindowOptions options)
    {
        options.API = GraphicsAPI.DefaultVulkan;
    }

    public void OnLoad(IWindow window)
    {
        _vk = Vk.GetApi();
    }

    public IRenderContext Context { get; }

    public void OnLoad(GameWindow window)
    {
        throw new NotImplementedException();
    }

    public void OnRender(float delta)
    {
        
    }

    public void Cleanup()
    {
        _vk.Dispose();
    }
}