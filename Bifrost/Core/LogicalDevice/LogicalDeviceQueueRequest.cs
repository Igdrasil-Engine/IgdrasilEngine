using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Bifrost.Core.GraphicsQueue;

namespace IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;

/// <summary>
/// Describes a single queue family request for logical device creation.
/// </summary>
public sealed class LogicalDeviceQueueRequest
{
    /// <summary>
    /// Index of the requested queue family.
    /// </summary>
    public required uint FamilyIndex { get; init; }

    /// <summary>
    /// Queue priorities for the requested family.
    /// </summary>
    public IReadOnlyList<float> Priorities { get; init; } = [1.0f];

    /// <summary>
    /// Intended roles for queues created from this request.
    /// </summary>
    public GraphicsQueueRoles Roles { get; init; }
}
