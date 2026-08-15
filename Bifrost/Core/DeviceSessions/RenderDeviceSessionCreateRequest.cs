using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;
using IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;
using IgdrasilEngine.Engine.Bifrost.Core.RenderPaths;

namespace IgdrasilEngine.Engine.Bifrost.Core.DeviceSessions;

/// <summary>
/// Describes how a backend should create a device session from a selected physical device.
/// </summary>
public sealed class RenderDeviceSessionCreateRequest(
    IPhysicalDevice physicalDevice,
    LogicalDeviceCreateOptions logicalDeviceOptions,
    RenderPathSelectionRequest? renderPathSelectionRequest = null)
{
    /// <summary>
    /// Gets the selected physical device.
    /// </summary>
    public IPhysicalDevice PhysicalDevice { get; } = physicalDevice;

    /// <summary>
    /// Gets the logical-device creation options.
    /// </summary>
    public LogicalDeviceCreateOptions LogicalDeviceOptions { get; } = logicalDeviceOptions;

    /// <summary>
    /// Gets the render-path selection request for the session.
    /// </summary>
    public RenderPathSelectionRequest RenderPathSelectionRequest { get; } = renderPathSelectionRequest ?? new RenderPathSelectionRequest();
}
