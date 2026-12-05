using IgdrasilEngine.Engine.Runtime.GPU;
using ComputeProgram = IgdrasilEngine.Engine.Runtime.GPU.Program;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture, Category("OpenCL")]
public class OpenClDeviceIdentityTests
{
    [Test]
    public void EveryEnumeratedDeviceCanBeSelectedWithoutSwitchingToAnotherGpu()
    {
        IReadOnlyList<ComputeDeviceDescriptor> devices;
        try { devices = ComputeDeviceDescriptor.Enumerate(); }
        catch (Exception ex) { Assert.Ignore($"OpenCL unavailable: {ex.Message}"); throw; }
        if (devices.Count == 0) Assert.Ignore("No OpenCL devices.");
        foreach (var descriptor in devices)
        {
            TestContext.Out.WriteLine($"{descriptor.Name}; UUID={Convert.ToHexString(descriptor.DeviceUuid.Span)}; Win32 interop extensions={descriptor.AdvertisesWin32Interop}");
            TestContext.Out.WriteLine(string.Join(" ", descriptor.Extensions.Where(e => e.Contains("external") || e.Contains("uuid"))));
            Assert.That(descriptor.Name, Is.Not.Empty);
            if (descriptor.DeviceUuid.Length > 0)
            {
                Assert.That(descriptor.DeviceUuid.Length, Is.EqualTo(16));
                Assert.That(descriptor.MatchesUuid(descriptor.DeviceUuid.Span), Is.True);
            }
            Assert.That(descriptor.MatchesUuid([]), Is.False);
            using var context = new ComputeContext(descriptor);
            using var device = new ComputeDevice(context);
            var actual = ComputeDeviceDescriptor.Describe(device);
            Assert.That(actual.Name, Is.EqualTo(descriptor.Name));
            Assert.That(actual.DeviceUuid.ToArray(), Is.EqualTo(descriptor.DeviceUuid.ToArray()));
            using var program = new ComputeProgram(device, "__kernel void identity_probe(__global float* v) { v[0] = 1.0f; }");
            using var kernel = program.CreateKernel("identity_probe");
            using var queue = new CommandQueue(device);
            using var value = MemoryObject<float>.CreateReadWrite(context, 1);
            kernel.SetArgs(value);
            kernel.Run1D(queue, 1, 1);
            var result = new float[1];
            value.Read(queue, 0, result);
            Assert.That(result[0], Is.EqualTo(1));
        }
    }
}
