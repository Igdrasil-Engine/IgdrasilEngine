using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Bifrost.Window;
using Silk.NET.Vulkan;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Core;

public sealed class VulkanPresentationBinding : IRenderPresentationBinding
{
    private readonly VulkanInstance _instance;
    private bool _disposed;

    public VulkanPresentationBinding(VulkanInstance instance, RenderWindow window, SurfaceKHR surface)
    {
        _instance = instance;
        Window = window;
        Surface = surface;
    }

    public RenderWindow Window { get; }

    public SurfaceKHR Surface { get; }

    public void Dispose()
    {
        if (_disposed)
            return;

        _instance.DestroySurface(Surface);
        _disposed = true;
    }
}
