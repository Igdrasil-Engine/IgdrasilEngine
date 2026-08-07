namespace IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;

public interface IPhysicalDevice
{
    public PhysicalDeviceProperties DeviceProperties { get; }
    public IEnumerable<string> DeviceFeatures { get; }
    
    public QueueFamilyProperties QueueFamilyProperties { get; }
    public IEnumerable<VersionedData<string>> GetDeviceExtensionProperties(string? layerName = null);
    public IEnumerable<VersionedData<(string name, string description, Version implementationVersion)>> DeviceLayerProperties { get; }
    
}