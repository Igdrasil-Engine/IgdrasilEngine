using IgdrasilEngine.Engine.Graphics.Core.Vulkan;

namespace IgdrasilEngine.Engine.Graphics;

public static class Vulkan
{
    public static void Initialize() => 
        GameWindow.AddRenderEngine(
            "OpenGL", 
            tasks => new VulkanPipeline(tasks)
        );
}