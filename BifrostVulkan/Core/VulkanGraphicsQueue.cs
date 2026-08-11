using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Bifrost.Core.GraphicsQueue;
using Silk.NET.Vulkan;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Core;

public class VulkanGraphicsQueue : IGraphicsQueue
{
    private readonly VulkanInstance _instance;
    private readonly Queue _queue;
    internal Queue QueueHandle => _queue;

    public uint FamilyIndex { get; }

    public uint QueueIndex { get; }

    public GraphicsQueueRoles Roles { get; }

    internal VulkanGraphicsQueue(
        VulkanInstance instance,
        Queue queue,
        uint familyIndex,
        uint queueIndex,
        GraphicsQueueRoles roles)
    {
        _instance = instance;
        _queue = queue;
        FamilyIndex = familyIndex;
        QueueIndex = queueIndex;
        Roles = roles;
    }
}
