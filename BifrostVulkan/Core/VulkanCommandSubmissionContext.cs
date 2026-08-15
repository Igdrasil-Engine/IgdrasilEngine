using IgdrasilEngine.Engine.Bifrost.Core.GraphicsQueue;
using Silk.NET.Vulkan;
using VulkanSemaphore = Silk.NET.Vulkan.Semaphore;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Core;

/// <summary>
/// Builds and executes Vulkan queue submissions without owning render command recording.
/// </summary>
public sealed unsafe class VulkanCommandSubmissionContext
{
    private readonly VulkanRenderBackend _backend;

    /// <summary>
    /// Raised after a Vulkan submission succeeded.
    /// </summary>
    public event Action<VulkanCommandSubmissionResult>? OnSubmitted;

    /// <summary>
    /// Raised when a Vulkan submission fails validation or queue execution.
    /// </summary>
    public event Action<VulkanCommandSubmissionResult>? OnSubmissionFailed;

    public VulkanCommandSubmissionContext(VulkanRenderBackend backend)
    {
        _backend = backend ?? throw new ArgumentNullException(nameof(backend));
    }

    /// <summary>
    /// Creates a default graphics submission request for the specified frame.
    /// </summary>
    /// <param name="frame">The acquired frame that should be rendered.</param>
    /// <param name="commandBuffers">The recorded command buffers to submit.</param>
    /// <param name="waitStages">Pipeline stages corresponding to the default wait semaphores.</param>
    /// <returns>A submission request ready for <see cref="Submit"/>.</returns>
    public VulkanCommandSubmissionRequest CreateDefaultRenderSubmission(
        VulkanPresentationFrame frame,
        IReadOnlyList<CommandBuffer> commandBuffers,
        IReadOnlyList<PipelineStageFlags> waitStages)
    {
        ArgumentNullException.ThrowIfNull(commandBuffers);
        ArgumentNullException.ThrowIfNull(waitStages);

        var graphicsQueue = _backend.VulkanLogicalDevice?.GetQueue(GraphicsQueueRoles.Graphics) as VulkanGraphicsQueue
            ?? throw new InvalidOperationException("Vulkan graphics queue is not available.");

        return new VulkanCommandSubmissionRequest(
            frame,
            graphicsQueue,
            commandBuffers,
            [frame.Resources.ImageAvailableSemaphore],
            waitStages,
            [frame.Resources.RenderFinishedSemaphore],
            frame.Resources.InFlightFence);
    }

    /// <summary>
    /// Executes a Vulkan queue submission described by the specified request.
    /// </summary>
    /// <param name="request">The submission request to execute.</param>
    /// <returns>The submission result.</returns>
    public VulkanCommandSubmissionResult Submit(VulkanCommandSubmissionRequest request)
    {
        var validationError = Validate(request);
        if (validationError != null)
        {
            var failedValidation = new VulkanCommandSubmissionResult(request, false, validationError);
            OnSubmissionFailed?.Invoke(failedValidation);
            return failedValidation;
        }

        var instance = _backend.Instance ?? throw new InvalidOperationException("Vulkan instance is not initialized.");

        var commandBuffers = request.CommandBuffers.ToArray();
        var waitSemaphores = request.WaitSemaphores.ToArray();
        var waitStages = request.WaitStages.ToArray();
        var signalSemaphores = request.SignalSemaphores.ToArray();

        fixed (CommandBuffer* commandBuffersPtr = commandBuffers)
        fixed (VulkanSemaphore* waitSemaphoresPtr = waitSemaphores)
        fixed (PipelineStageFlags* waitStagesPtr = waitStages)
        fixed (VulkanSemaphore* signalSemaphoresPtr = signalSemaphores)
        {
            var submitInfo = new SubmitInfo
            {
                SType = StructureType.SubmitInfo,
                WaitSemaphoreCount = (uint)waitSemaphores.Length,
                PWaitSemaphores = waitSemaphores.Length == 0 ? null : waitSemaphoresPtr,
                PWaitDstStageMask = waitStages.Length == 0 ? null : waitStagesPtr,
                CommandBufferCount = (uint)commandBuffers.Length,
                PCommandBuffers = commandBuffers.Length == 0 ? null : commandBuffersPtr,
                SignalSemaphoreCount = (uint)signalSemaphores.Length,
                PSignalSemaphores = signalSemaphores.Length == 0 ? null : signalSemaphoresPtr
            };

            var result = instance.Vulkan.QueueSubmit(
                request.Queue.QueueHandle,
                1,
                &submitInfo,
                request.Fence);

            if (result != Result.Success)
            {
                var failedSubmit = new VulkanCommandSubmissionResult(
                    request,
                    false,
                    $"Failed to submit Vulkan commands. Result: {result}");
                OnSubmissionFailed?.Invoke(failedSubmit);
                return failedSubmit;
            }
        }

        var success = new VulkanCommandSubmissionResult(request, true, null);
        OnSubmitted?.Invoke(success);
        return success;
    }

    private static string? Validate(VulkanCommandSubmissionRequest request)
    {
        if (request.CommandBuffers.Count == 0)
            return "Vulkan submission requires at least one command buffer.";

        if (request.WaitSemaphores.Count != request.WaitStages.Count)
            return "The number of wait semaphores must match the number of wait stages.";

        return null;
    }
}
