namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Physical Vulkan identity and capabilities for opaque Win32 external-object exports.</summary>
public sealed class ForgeDeviceInteropInfo
{
    /// <summary>Sixteen raw Khronos UUID bytes, directly comparable to CL_DEVICE_UUID_KHR.</summary>
    public ReadOnlyMemory<byte> DeviceUuid { get; }
    /// <summary>Sixteen raw driver UUID bytes.</summary>
    public ReadOnlyMemory<byte> DriverUuid { get; }
    /// <summary>Whether Vulkan can export an optimal-tiling RGBA8 UNORM sampled/storage image.</summary>
    public bool SupportsRgba8ImageExport { get; }
    /// <summary>Whether Vulkan can export an opaque Win32 binary semaphore.</summary>
    public bool SupportsSemaphoreExport { get; }

    internal ForgeDeviceInteropInfo(byte[] deviceUuid, byte[] driverUuid, uint flags)
    {
        DeviceUuid = deviceUuid;
        DriverUuid = driverUuid;
        SupportsRgba8ImageExport = (flags & 1) != 0;
        SupportsSemaphoreExport = (flags & 2) != 0;
    }
}
