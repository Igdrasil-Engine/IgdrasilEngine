using System.Runtime.InteropServices;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Runtime.GPU;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture, Category("Vulkan"), Category("OpenCL")]
public class ForgeOpenClDeviceMatchingTests
{
    [Test, Apartment(ApartmentState.STA)]
    public void OpenClIdentityMatchesTheDeviceActuallyOpenedByForge()
    {
        if (!OperatingSystem.IsWindows()) Assert.Ignore("Windows Forge bridge required.");
        if (!NativeLibrary.TryLoad("Bifrost", out var library)) Assert.Ignore("Native Bifrost is unavailable.");
        NativeLibrary.Free(library);
        var candidates = ComputeDeviceDescriptor.Enumerate();
        var selected = candidates.FirstOrDefault(d => d.AdvertisesWin32Interop);
        if (selected == null) Assert.Ignore("No OpenCL device advertises Win32 interop extensions.");
        using var graphics = ForgeContext.CreateVulkan(selected.Name, validation: true);
        using var window = graphics.OpenWindow(new ForgeWindowOptions { Width = 64, Height = 64, Title = "Interop device probe" });
        var info = graphics.GetDeviceInteropInfo();
        TestContext.Out.WriteLine($"Forge UUID={Convert.ToHexString(info.DeviceUuid.Span)}; RGBA8 export={info.SupportsRgba8ImageExport}; semaphore export={info.SupportsSemaphoreExport}");
        using (Assert.EnterMultipleScope())
        {
            Assert.That(info.DeviceUuid.Length, Is.EqualTo(16));
            Assert.That(info.DriverUuid.Length, Is.EqualTo(16));
            Assert.That(selected.MatchesUuid(info.DeviceUuid.Span), Is.True, "Name-based selection must be confirmed by raw device UUID.");
            Assert.That(candidates.Count(d => d.MatchesUuid(info.DeviceUuid.Span)), Is.EqualTo(1));
        }
        using var context = new ComputeContext(selected);
        using var device = new ComputeDevice(context);
        using var cache = new ProgramCache(device, directory: "");
        using var lease = cache.Acquire("__kernel void probe(__global float* p) { p[0] = 2.0f; }");
        using var kernel = lease.CreateKernel("probe");
        using var queue = new CommandQueue(device);
        using var output = MemoryObject<float>.CreateReadWrite(context, 1);
        kernel.SetArgs(output);
        kernel.Run1D(queue, 1, 1);
        var value = new float[1];
        output.Read(queue, 0, value);
        Assert.That(value[0], Is.EqualTo(2));
    }
}
