using IgdrasilEngine.Engine.Graphics.Core.Vulkan;

namespace IgdrasilEngine.Engine.Graphics;

public static class Vulkan
{
    public static void Initialize() => 
        GameWindow.AddRenderEngine(
            "Vulkan", 
            tasks => new VulkanPipeline(tasks)
        );
}