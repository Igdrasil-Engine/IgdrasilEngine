namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Core;

/// <summary>
/// Describes an acquired Vulkan presentation frame and its synchronization state.
/// </summary>
/// <param name="Context">The presentation context that owns the frame.</param>
/// <param name="Sequence">The coordinator-assigned frame sequence number.</param>
/// <param name="ImageIndex">The acquired swapchain image index.</param>
/// <param name="Resources">Synchronization primitives reserved for the frame slot.</param>
public readonly record struct VulkanPresentationFrame(
    VulkanPresentationContext Context,
    ulong Sequence,
    uint ImageIndex,
    VulkanPresentationFrameResources Resources);
