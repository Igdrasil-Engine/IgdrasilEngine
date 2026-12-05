using IgdrasilEngine.Engine.Runtime.GPU;
using Silk.NET.OpenCL;
using ComputeProgram = IgdrasilEngine.Engine.Runtime.GPU.Program;

namespace IgdrasilProjectTests.Tests.Integration;

[TestFixture]
public class DoublePrecisionComputeTests
{
    [TestCase(DeviceType.Gpu, DeviceType.Cpu)]
    [TestCase(DeviceType.Cpu, DeviceType.Cpu)]
    public void RequiredPrecisionSelectsCapableDeviceAndExecutesDoubleVectors(DeviceType preferred, DeviceType fallback)
    {
        IReadOnlyList<ComputeDeviceDescriptor> devices;
        try { devices = ComputeDeviceDescriptor.Enumerate(); }
        catch (TypeInitializationException error) when (error.InnerException is DllNotFoundException)
        {
            Assert.Ignore("No native OpenCL loader is installed or packaged for this test host.");
            return;
        }
        if (!devices.Any(device => device.SupportsDoublePrecision))
            Assert.Ignore("The test host has no FP64-capable OpenCL device.");
        if (preferred == DeviceType.Cpu)
        {
            // Requesting a CPU alone must not silently select a GPU when the host has no CPU ICD.
            try { using var probe = new ComputeContext(DeviceType.Cpu, DeviceType.Cpu); }
            catch (IgdrasilEngine.Engine.Exceptions.ComputeException)
            {
                Assert.Ignore("The test host has no CPU OpenCL context.");
            }
        }
        using var context = new ComputeContext(preferred, fallback, requireDoublePrecision: true);
        using var device = new ComputeDevice(context);
        Assert.That(ComputeDeviceDescriptor.Describe(device).SupportsDoublePrecision, Is.True);
        using var queue = new CommandQueue(device);
        using var program = new ComputeProgram(device, """
            #if defined(cl_khr_fp64)
            #pragma OPENCL EXTENSION cl_khr_fp64 : enable
            #elif defined(cl_amd_fp64)
            #pragma OPENCL EXTENSION cl_amd_fp64 : enable
            #endif
            __kernel void fp64(__global double* output) {
                double3 value = (double3)(1.0000000001, 2.0, 3.0);
                output[0] = value.x - 1.0;
                output[1] = dot(value.yz, value.yz);
            }
            """);
        using var kernel = program.CreateKernel("fp64");
        using var output = new MemoryObject<double>(context, new double[2], MemFlags.ReadWrite);
        kernel.SetArgument(0, output);
        kernel.Run(queue, [1], [1]);
        queue.Wait();
        var values = new double[2];
        output.Read(queue, 0, values);
        Assert.That(values[0], Is.EqualTo(1e-10).Within(1e-16));
        Assert.That(values[1], Is.EqualTo(13.0));
    }
}
