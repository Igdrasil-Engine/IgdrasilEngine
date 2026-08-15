using Silk.NET.Vulkan;
using VulkanSemaphore = Silk.NET.Vulkan.Semaphore;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Core;

/// <summary>
/// Describes a single Vulkan queue submission for a presentation frame.
/// </summary>
/// <param name="Frame">The presentation frame that owns synchronization resources for the submit.</param>
/// <param name="Queue">The queue that should execute the submission.</param>
/// <param name="CommandBuffers">The command buffers to submit.</param>
/// <param name="WaitSemaphores">Semaphores that must be signaled before execution begins.</param>
/// <param name="WaitStages">Pipeline stages corresponding to <paramref name="WaitSemaphores"/>.</param>
/// <param name="SignalSemaphores">Semaphores that should be signaled when execution completes.</param>
/// <param name="Fence">The fence that should be signaled when submission completes.</param>
public readonly record struct VulkanCommandSubmissionRequest(
    VulkanPresentationFrame Frame,
    VulkanGraphicsQueue Queue,
    IReadOnlyList<CommandBuffer> CommandBuffers,
    IReadOnlyList<VulkanSemaphore> WaitSemaphores,
    IReadOnlyList<PipelineStageFlags> WaitStages,
    IReadOnlyList<VulkanSemaphore> SignalSemaphores,
    Fence Fence);
