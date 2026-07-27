using Silk.NET.OpenGL;
using Silk.NET.Vulkan;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Graphics.Core.Vulkan;

public class VulkanPipeline : IGraphicsPipeline
{
    private readonly List<GraphicsLoadingTask> _loaders;
    private Vk _vk;
    private VulkanRenderContext _context;

    public VulkanPipeline(List<GraphicsLoadingTask> loaders)
    {
        _loaders = loaders;
    }

    public void OnInit(ref Silk.NET.Windowing.WindowOptions options)
    {
        options.API = GraphicsAPI.DefaultVulkan;
    }

    public event Action<IRenderContext, float>? OnRender;

    public void OnLoad(IWindow window)
    {
        _vk = Vk.GetApi();
        _context = new VulkanRenderContext(_vk);
        foreach (var loader in _loaders) 
            loader.Load();
        // _vk.Enable(EnableCap.DepthTest);
        // _vk.Enable(EnableCap.Blend);
    }

    public IRenderContext Context { get; }

    public void OnLoad(GameWindow window)
    {
        throw new NotImplementedException();
    }

    public void Cleanup()
    {
        _vk.Dispose();
    }
}