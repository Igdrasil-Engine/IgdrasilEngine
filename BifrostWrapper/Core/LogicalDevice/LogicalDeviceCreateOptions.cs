namespace IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;

/// <summary>
/// Options used to create a logical device from a selected physical device.
/// </summary>
public sealed class LogicalDeviceCreateOptions
{
    /// <summary>
    /// Requested queue families and priorities for the logical device.
    /// </summary>
    public IReadOnlyList<LogicalDeviceQueueRequest> Queues { get; init; } = [];

    /// <summary>
    /// Requested backend-agnostic logical device features.
    /// </summary>
    public LogicalDeviceFeatureRequirements Features { get; init; } = new();

    /// <summary>
    /// Required device extensions.
    /// </summary>
    public IReadOnlyList<string> Extensions { get; init; } = [];
}
