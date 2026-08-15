namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Core;

/// <summary>
/// Describes the outcome of a Vulkan queue submission.
/// </summary>
/// <param name="Request">The submission request that was executed.</param>
/// <param name="IsSuccess">Indicates whether queue submission succeeded.</param>
/// <param name="Error">The failure message when submission was not successful.</param>
public readonly record struct VulkanCommandSubmissionResult(
    VulkanCommandSubmissionRequest Request,
    bool IsSuccess,
    string? Error);
