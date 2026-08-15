using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;
using IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;
using IgdrasilEngine.Engine.Bifrost.Core.RenderPaths;

namespace IgdrasilEngine.Engine.Bifrost.Core.DeviceSessions;

/// <summary>
/// Represents an activated backend device session selected by the higher-level pipeline.
/// </summary>
public sealed class RenderDeviceSession(
    IRenderBackend backend,
    IPhysicalDevice physicalDevice,
    ILogicalDevice logicalDevice,
    LogicalDeviceCreateOptions createOptions,
    RenderPathDescriptor activeRenderPath)
{
    /// <summary>
    /// Gets the backend that owns the session.
    /// </summary>
    public IRenderBackend Backend { get; } = backend;

    /// <summary>
    /// Gets the selected physical device.
    /// </summary>
    public IPhysicalDevice PhysicalDevice { get; } = physicalDevice;

    /// <summary>
    /// Gets the created logical device.
    /// </summary>
    public ILogicalDevice LogicalDevice { get; } = logicalDevice;

    /// <summary>
    /// Gets the logical-device creation options used for the session.
    /// </summary>
    public LogicalDeviceCreateOptions CreateOptions { get; } = createOptions;

    /// <summary>
    /// Gets the render path selected for the session.
    /// </summary>
    public RenderPathDescriptor ActiveRenderPath { get; } = activeRenderPath;
}
