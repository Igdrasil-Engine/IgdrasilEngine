using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;
using IgdrasilLogging.Engine.Logging;
using Silk.NET.Core.Contexts;

namespace IgdrasilEngine.Engine.Bifrost.Window;

public class LoadProperties(ILogger? logger, GameWindow gameWindow, Func<IPhysicalDevice, long> deviceOrderFunction)
{
    public ILogger? Logger => logger;
    public IVkSurface? VkSurface => gameWindow.Window.VkSurface;
    public string Title => gameWindow.Window.Title;
    public Version AppVersion => gameWindow.AppVersion;
    public Func<IPhysicalDevice, long> DeviceOrderFunction => deviceOrderFunction;
}