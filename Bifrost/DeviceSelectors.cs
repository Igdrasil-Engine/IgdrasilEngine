using IgdrasilEngine.Engine.Bifrost.Core;
using IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;

namespace IgdrasilEngine.Engine.Bifrost;

public static class DeviceSelectors
{
    public static Func<IEnumerable<IPhysicalDevice>, IPhysicalDevice> ScoreBasedSelector() =>
        devices => devices.First();
}