using IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;

namespace IgdrasilEngine.Engine.Bifrost;

public static class DeviceSelectors
{
    private const long HardRejectScore = 1_000_000;

    /// <summary>
    /// Default selector that prefers devices suitable for modern window rendering.
    /// </summary>
    public static Func<IPhysicalDevice, long> Default =>
        Combine(
            RequireGraphicsSupport(),
            PreferGraphicsPresent(),
            PreferDiscreteGpu()
        );

    /// <summary>
    /// Returns a selector that combines multiple scoring rules.
    /// </summary>
    /// <param name="selectors">Selectors to evaluate in order.</param>
    /// <returns>A combined selector score where lower values are preferred.</returns>
    public static Func<IPhysicalDevice, long> Combine(params Func<IPhysicalDevice, long>[] selectors)
    {
        ArgumentNullException.ThrowIfNull(selectors);

        return device =>
        {
            ArgumentNullException.ThrowIfNull(device);

            long score = 0;
            foreach (var selector in selectors)
            {
                ArgumentNullException.ThrowIfNull(selector);
                score += selector(device);
            }

            return score;
        };
    }

    /// <summary>
    /// Rejects devices that do not expose a graphics-capable queue family.
    /// </summary>
    /// <returns>A selector score where unsupported devices receive a heavy penalty.</returns>
    public static Func<IPhysicalDevice, long> RequireGraphicsSupport() =>
        device => device.QueueFamilyProperties.HasGraphicsQueue ? 0 : HardRejectScore;

    /// <summary>
    /// Rejects devices that do not expose a present-capable queue family.
    /// </summary>
    /// <returns>A selector score where unsupported devices receive a heavy penalty.</returns>
    public static Func<IPhysicalDevice, long> RequirePresentSupport() =>
        device => device.QueueFamilyProperties.HasPresentQueue ? 0 : HardRejectScore;

    /// <summary>
    /// Prefers devices that expose a single queue family supporting both graphics and presentation.
    /// </summary>
    /// <returns>A selector score where lower values are preferred.</returns>
    public static Func<IPhysicalDevice, long> PreferGraphicsPresent() =>
        device => device.QueueFamilyProperties.FirstGraphicsPresentFamily != null ? 0 : 100;

    /// <summary>
    /// Prefers discrete GPUs over integrated, virtual, CPU, and fallback devices.
    /// </summary>
    /// <returns>A selector score where lower values are preferred.</returns>
    public static Func<IPhysicalDevice, long> PreferDiscreteGpu() =>
        device => device.DeviceProperties.DeviceType switch
        {
            DeviceType.DiscreteGpu => 0,
            DeviceType.IntegratedGpu => 100,
            DeviceType.VirtualGpu => 200,
            DeviceType.Cpu => 300,
            _ => 400
        };
}
