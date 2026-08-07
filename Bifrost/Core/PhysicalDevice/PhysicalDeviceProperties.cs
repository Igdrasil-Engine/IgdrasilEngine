namespace IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;

public struct PhysicalDeviceProperties(
    Version apiVersion,
    string deviceName,
    DeviceType deviceType,
    Dictionary<string, ulong> limits,
    Dictionary<string, object> additionalProperties
) {
    public string DeviceName => deviceName;
    public Version ApiVersion => apiVersion;
    public DeviceType DeviceType => deviceType;
    public Dictionary<string, ulong> Limits => limits;
    public Dictionary<string, object> AdditionalProperties => additionalProperties;
}