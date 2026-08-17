namespace IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;

/// <summary>
/// Backend-agnostic feature requirements requested during logical device creation.
/// </summary>
public sealed class LogicalDeviceFeatureRequirements
{
    /// <summary>
    /// Requests sampler anisotropy support.
    /// </summary>
    public bool SamplerAnisotropy { get; init; }

    /// <summary>
    /// Requests support for non-solid polygon fill modes such as wireframe.
    /// </summary>
    public bool FillModeNonSolid { get; init; }

    /// <summary>
    /// Requests support for wide line rasterization.
    /// </summary>
    public bool WideLines { get; init; }

    /// <summary>
    /// Requests support for GPU buffer device addresses.
    /// </summary>
    public bool BufferDeviceAddress { get; init; }

    /// <summary>
    /// Requests support for the Vulkan-style Synchronization2 model when available.
    /// </summary>
    public bool Synchronization2 { get; init; }

    /// <summary>
    /// Requests support for dynamic rendering without predefined render passes when available.
    /// </summary>
    public bool DynamicRendering { get; init; }
}
