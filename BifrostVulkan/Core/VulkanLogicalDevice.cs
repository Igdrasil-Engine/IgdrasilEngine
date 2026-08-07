using IgdrasilEngine.Engine.Bifrost.Core;
using Silk.NET.Vulkan;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Core;

public class VulkanLogicalDevice : ILogicalDevice
{
    private VulkanInstance _instance;

    public VulkanLogicalDevice(VulkanInstance instance)
    {
        _instance = instance;
    }
}