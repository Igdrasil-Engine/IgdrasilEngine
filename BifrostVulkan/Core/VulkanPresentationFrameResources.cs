using Silk.NET.Vulkan;
using VulkanSemaphore = Silk.NET.Vulkan.Semaphore;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Core;

/// <summary>
/// Describes synchronization resources reserved for the current Vulkan presentation frame.
/// </summary>
/// <param name="FrameIndex">The frame slot index in the frames-in-flight ring buffer.</param>
/// <param name="ImageAvailableSemaphore">The semaphore signaled when a swapchain image becomes available.</param>
/// <param name="RenderFinishedSemaphore">The semaphore that should be signaled by rendering before presentation.</param>
/// <param name="InFlightFence">The fence that should be signaled when frame submission completes.</param>
public readonly record struct VulkanPresentationFrameResources(
    uint FrameIndex,
    VulkanSemaphore ImageAvailableSemaphore,
    VulkanSemaphore RenderFinishedSemaphore,
    Fence InFlightFence);
