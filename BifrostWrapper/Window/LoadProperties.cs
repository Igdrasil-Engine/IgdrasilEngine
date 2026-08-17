using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;
using IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;
using IgdrasilLogging.Engine.Logging;
using Silk.NET.Core.Contexts;

namespace IgdrasilEngine.Engine.Bifrost.Window;

public class LoadProperties(
    ILogger? logger,
    WindowManager? manager,
    Version appVersion,
    string title,
    IVkSurface? vkSurface,
    Func<IPhysicalDevice, long> deviceOrderFunction,
    LogicalDeviceCreateOptions logicalDeviceOptions)
{
    public WindowManager? Manager { get; } = manager;

    public ILogger? Logger => logger;

    public Version AppVersion { get; } = appVersion;

    public string Title { get; } = title;

    public IVkSurface? VkSurface { get; } = vkSurface;

    public Func<IPhysicalDevice, long> DeviceOrderFunction => deviceOrderFunction;

    public LogicalDeviceCreateOptions LogicalDeviceOptions => logicalDeviceOptions;
}
