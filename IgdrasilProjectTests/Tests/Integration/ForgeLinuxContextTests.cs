using System.Runtime.InteropServices;
using IgdrasilEngine.Engine.Bifrost.Forge;

namespace IgdrasilProjectTests.Tests.Integration;

[TestFixture]
[Platform("Linux")]
public class ForgeLinuxContextTests
{
    [TestCase(false)]
    [TestCase(true)]
    public void CreatesRealNativeVulkanContextOnLinux(bool selectDeviceByName)
    {
        if (!NativeLibrary.TryLoad("Bifrost", typeof(ForgeContext).Assembly, null, out var library))
            Assert.Ignore("Build libBifrost.so and make it available to the Linux test host.");
        NativeLibrary.Free(library);

        using var context = selectDeviceByName
            ? ForgeContext.CreateVulkan("Linux context regression")
            : ForgeContext.CreateVulkan();
        Assert.That(context, Is.Not.Null);
    }
}
