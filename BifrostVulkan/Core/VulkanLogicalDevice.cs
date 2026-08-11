using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Bifrost.Core.GraphicsQueue;
using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;
using Silk.NET.Vulkan;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Core;

public class VulkanLogicalDevice : ILogicalDevice
{
    private readonly VulkanInstance _instance;
    private readonly Device _device;
    private readonly IGraphicsQueue[] _queues;
    private readonly Dictionary<GraphicsQueueRoles, IGraphicsQueue> _queuesByRole;
    internal Device DeviceHandle => _device;

    public IReadOnlyCollection<IGraphicsQueue> Queues => _queues;

    public IGraphicsQueue? GetQueue(GraphicsQueueRoles roles)
    {
        if (roles == GraphicsQueueRoles.None)
            return null;

        return _queuesByRole.TryGetValue(roles, out var queue)
            ? queue
            : _queues.FirstOrDefault(queue => (queue.Roles & roles) == roles);
    }

    internal VulkanLogicalDevice(
        VulkanInstance instance,
        Device device,
        IReadOnlyList<LogicalDeviceQueueRequest> queueRequests)
    {
        _instance = instance;
        _device = device;
        _queuesByRole = [];

        _queues = new IGraphicsQueue[queueRequests.Sum(static request => request.Priorities.Count)];
        var queueIndex = 0;
        foreach (var queueRequest in queueRequests)
        {
            for (uint familyQueueIndex = 0; familyQueueIndex < queueRequest.Priorities.Count; familyQueueIndex++)
            {
                _instance.Vulkan.GetDeviceQueue(_device, queueRequest.FamilyIndex, familyQueueIndex, out var queue);
                var graphicsQueue = new VulkanGraphicsQueue(
                    _instance,
                    queue,
                    queueRequest.FamilyIndex,
                    familyQueueIndex,
                    queueRequest.Roles);
                _queues[queueIndex++] = graphicsQueue;
                RegisterQueueRoles(graphicsQueue);
            }
        }
    }

    private void RegisterQueueRoles(IGraphicsQueue queue)
    {
        if (!RegisterQueueRole(queue, GraphicsQueueRoles.Graphics))
            _instance.Logger?.Warning($"Queue family {queue.FamilyIndex} does not support graphics operations.");
        if (!RegisterQueueRole(queue, GraphicsQueueRoles.Compute))
            _instance.Logger?.Warning($"Queue family {queue.FamilyIndex} does not support compute operations.");
        if (!RegisterQueueRole(queue, GraphicsQueueRoles.Transfer))
            _instance.Logger?.Warning($"Queue family {queue.FamilyIndex} does not support transfer operations.");
        if (!RegisterQueueRole(queue, GraphicsQueueRoles.Present))
            _instance.Logger?.Warning($"Queue family {queue.FamilyIndex} does not support presentation.");
        if (!RegisterQueueRole(queue, GraphicsQueueRoles.SparseBinding))
            _instance.Logger?.Warning($"Queue family {queue.FamilyIndex} does not support sparse binding.");
    }

    private bool RegisterQueueRole(IGraphicsQueue queue, GraphicsQueueRoles role) => 
        (queue.Roles & role) != 0 && _queuesByRole.TryAdd(role, queue);
}
