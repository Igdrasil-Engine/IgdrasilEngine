using IgdrasilEngine.Engine.Bifrost.Window;
using VulkanSemaphore = Silk.NET.Vulkan.Semaphore;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Core;

/// <summary>
/// Orchestrates a Vulkan presentation loop without implementing render commands.
/// </summary>
public sealed class VulkanPresentationLoopHost(VulkanPresentationFrameCoordinator frameCoordinator)
{
    /// <summary>
    /// Raised after a Vulkan frame was acquired and before render submission should begin.
    /// </summary>
    public event Action<VulkanPresentationFrame>? OnFrameReadyForRender;

    /// <summary>
    /// Raised after the frame fence was reset and the frame is ready for queue submission.
    /// </summary>
    public event Action<VulkanPresentationFrame>? OnFrameReadyForSubmission;

    /// <summary>
    /// Tries to process a single Vulkan presentation frame for the specified window.
    /// </summary>
    /// <param name="window">The window whose Vulkan presentation context should be processed.</param>
    /// <param name="renderFrame">Callback that should record and submit Vulkan work for the acquired frame.</param>
    /// <returns><see langword="true"/> if the frame was acquired and presented; otherwise, <see langword="false"/>.</returns>
    public bool TryProcessFrame(RenderWindow window, Action<VulkanPresentationFrame> renderFrame)
    {
        ArgumentNullException.ThrowIfNull(window);
        ArgumentNullException.ThrowIfNull(renderFrame);

        if (window.PresentationContext is not VulkanPresentationContext context)
            return false;

        return TryProcessFrame(context, renderFrame);
    }

    /// <summary>
    /// Tries to process a single Vulkan presentation frame for the specified context.
    /// </summary>
    /// <param name="context">The Vulkan presentation context that should provide the frame.</param>
    /// <param name="renderFrame">Callback that should record and submit Vulkan work for the acquired frame.</param>
    /// <param name="presentWaitSemaphores">Optional semaphores that presentation should wait on. Defaults to the frame render-finished semaphore.</param>
    /// <returns><see langword="true"/> if the frame was acquired and presented; otherwise, <see langword="false"/>.</returns>
    public bool TryProcessFrame(
        VulkanPresentationContext context,
        Action<VulkanPresentationFrame> renderFrame,
        IReadOnlyList<VulkanSemaphore>? presentWaitSemaphores = null)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(renderFrame);

        if (!frameCoordinator.TryBeginFrame(context, out var frame))
            return false;

        frameCoordinator.ResetFrameFence(frame);
        OnFrameReadyForRender?.Invoke(frame);
        OnFrameReadyForSubmission?.Invoke(frame);

        // TODO: Record and submit Vulkan commands here.
        // 1. Wait on frame.Resources.ImageAvailableSemaphore in vkQueueSubmit.
        // 2. Record render commands that target frame.ImageIndex / context image views.
        // 3. Signal frame.Resources.RenderFinishedSemaphore when rendering completes.
        // 4. Signal frame.Resources.InFlightFence from the same submit.
        // Recommended integration point: VulkanCommandSubmissionContext.CreateDefaultRenderSubmission + Submit.
        renderFrame(frame);

        var waitSemaphores = presentWaitSemaphores
            ?? VulkanPresentationFrameCoordinator.BuildDefaultPresentWaitSemaphores(frame);
        return frameCoordinator.TryPresentFrame(frame, waitSemaphores);
    }

    /// <summary>
    /// Invalidates the specified Vulkan presentation context.
    /// </summary>
    /// <param name="context">The Vulkan presentation context to invalidate.</param>
    public void Invalidate(VulkanPresentationContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.Invalidate();
    }
}
