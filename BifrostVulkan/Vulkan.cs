namespace IgdrasilEngine.Engine.Bifrost.Vulkan;

public static class Vulkan
{
    public static void Initialize() => 
        GameWindow.AddRenderEngine(new VulkanPipeline());
}