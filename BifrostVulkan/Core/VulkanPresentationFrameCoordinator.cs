using Silk.NET.Vulkan;
using VulkanSemaphore = Silk.NET.Vulkan.Semaphore;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Core;

/// <summary>
/// Coordinates Vulkan presentation frame boundaries without submitting render commands.
/// </summary>
public sealed class VulkanPresentationFrameCoordinator
{
    private ulong _sequence;

    /// <summary>
    /// Raised when a Vulkan frame was successfully acquired.
    /// </summary>
    public event Action<VulkanPresentationFrame>? OnFrameStarted;

    /// <summary>
    /// Raised when a Vulkan frame was successfully presented.
    /// </summary>
    public event Action<VulkanPresentationFrame>? OnFramePresented;

    /// <summary>
    /// Raised when frame progress should be retried later.
    /// </summary>
    public event Action<VulkanPresentationContext>? OnFrameDeferred;

    /// <summary>
    /// Tries to begin a Vulkan presentation frame.
    /// </summary>
    public bool TryBeginFrame(VulkanPresentationContext context, out VulkanPresentationFrame frame)
    {
        ArgumentNullException.ThrowIfNull(context);

        frame = default;
        if (!context.TryAcquireNextImage(out var imageIndex))
        {
            OnFrameDeferred?.Invoke(context);
            return false;
        }

        frame = new VulkanPresentationFrame(
            context,
            ++_sequence,
            imageIndex,
            context.CurrentFrameResources);
        OnFrameStarted?.Invoke(frame);
        return true;
    }

    /// <summary>
    /// Resets the fence associated with the frame before backend-specific command submission.
    /// </summary>
    public void ResetFrameFence(VulkanPresentationFrame frame) => frame.Context.ResetCurrentFrameFence();

    /// <summary>
    /// Tries to present the specified frame.
    /// </summary>
    public bool TryPresentFrame(VulkanPresentationFrame frame)
        => TryPresentFrame(frame, []);

    /// <summary>
    /// Tries to present the specified frame after waiting on the provided semaphores.
    /// </summary>
    public bool TryPresentFrame(VulkanPresentationFrame frame, IReadOnlyList<VulkanSemaphore> waitSemaphores)
    {
        if (!frame.Context.TryPresent(frame.ImageIndex, waitSemaphores))
        {
            OnFrameDeferred?.Invoke(frame.Context);
            return false;
        }

        OnFramePresented?.Invoke(frame);
        return true;
    }

    /// <summary>
    /// Returns the default render-finished semaphore reserved for the frame.
    /// </summary>
    public static IReadOnlyList<VulkanSemaphore> BuildDefaultPresentWaitSemaphores(VulkanPresentationFrame frame)
        => [frame.Resources.RenderFinishedSemaphore];
}
