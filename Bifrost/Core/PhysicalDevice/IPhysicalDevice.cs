using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;

namespace IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;

public interface IPhysicalDevice
{
    /// <summary>
    /// Properties reported by the physical device.
    /// </summary>
    public PhysicalDeviceProperties DeviceProperties { get; }

    /// <summary>
    /// Supported feature names reported by the physical device.
    /// </summary>
    public IEnumerable<string> DeviceFeatures { get; }

    /// <summary>
    /// Queue family information reported by the physical device.
    /// </summary>
    public QueueFamilyProperties QueueFamilyProperties { get; }

    /// <summary>
    /// Enumerates supported device extensions.
    /// </summary>
    /// <param name="layerName">Optional layer filter.</param>
    /// <returns>Supported device extensions and their versions.</returns>
    public IEnumerable<VersionedData<string>> GetDeviceExtensionProperties(string? layerName = null);

    /// <summary>
    /// Enumerates device layer properties.
    /// </summary>
    public IEnumerable<VersionedData<(string name, string description, Version implementationVersion)>> DeviceLayerProperties { get; }

    /// <summary>
    /// Creates a logical device with the provided options.
    /// </summary>
    /// <param name="options">Logical device creation options.</param>
    /// <returns>A created logical device wrapper.</returns>
    public ILogicalDevice CreateLogicalDevice(LogicalDeviceCreateOptions options);
}
