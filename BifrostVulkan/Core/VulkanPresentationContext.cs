using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Bifrost.Window;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Core;

public sealed class VulkanPresentationContext : IRenderPresentationContext
{
    private bool _disposed;

    public VulkanPresentationContext(RenderWindow window, VulkanPresentationBinding binding)
    {
        Window = window;
        Binding = binding;
    }

    public RenderWindow Window { get; }

    public VulkanPresentationBinding Binding { get; }

    public bool IsInvalidated { get; private set; }

    public void Invalidate()
    {
        if (_disposed)
            return;

        IsInvalidated = true;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        Binding.Dispose();
        _disposed = true;
    }
}
