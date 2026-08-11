using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Bifrost.Core.GraphicsQueue;

namespace IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;

public interface ILogicalDevice
{
    /// <summary>
    /// All queues created for the logical device.
    /// </summary>
    public IReadOnlyCollection<IGraphicsQueue> Queues { get; }

    /// <summary>
    /// Gets the first queue that satisfies the requested role flags.
    /// </summary>
    /// <param name="roles">Requested queue role flags.</param>
    /// <returns>The matching queue, or <see langword="null"/> when no queue satisfies the request.</returns>
    public IGraphicsQueue? GetQueue(GraphicsQueueRoles roles);
}
