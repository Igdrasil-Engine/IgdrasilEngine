using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;
using IgdrasilEngine.Engine.Bifrost.Core.RenderPaths;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.RenderPaths;

/// <summary>
/// Builds Vulkan render path descriptors for the current backend state.
/// </summary>
public static class VulkanRenderPathCatalog
{
    /// <summary>
    /// Builds the Vulkan render path descriptors for the active logical-device feature set.
    /// </summary>
    /// <param name="features">The active logical-device features.</param>
    /// <returns>The Vulkan render path descriptors.</returns>
    public static IReadOnlyList<RenderPathDescriptor> Build(LogicalDeviceFeatureRequirements features)
    {
        ArgumentNullException.ThrowIfNull(features);

        return
        [
            new RenderPathDescriptor(
                "Vulkan.DynamicRendering",
                "Vulkan Dynamic Rendering",
                RenderPathKind.DynamicRendering,
                priority: 300,
                supportedModes: [RenderPathExecutionMode.Presentation, RenderPathExecutionMode.Headless],
                requiredFeatures: new LogicalDeviceFeatureRequirements
                {
                    DynamicRendering = true
                },
                requiredExtensions: [],
                isAvailable: features.DynamicRendering),
            new RenderPathDescriptor(
                "Vulkan.LegacyRenderPass",
                "Vulkan Legacy Render Pass",
                RenderPathKind.LegacyRenderPass,
                priority: 200,
                supportedModes: [RenderPathExecutionMode.Presentation, RenderPathExecutionMode.Headless]),
            new RenderPathDescriptor(
                "Vulkan.HeadlessTransfer",
                "Vulkan Headless Transfer",
                RenderPathKind.TransferOnly,
                priority: 100,
                supportedModes: [RenderPathExecutionMode.Headless])
        ];
    }
}
