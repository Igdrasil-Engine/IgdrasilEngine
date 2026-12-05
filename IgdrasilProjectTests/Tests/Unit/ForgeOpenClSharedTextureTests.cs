using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;
using IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Runtime.GPU;
using IgdrasilEngine.Engine.Runtime.GPU.Forge;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture, Category("Vulkan"), Category("OpenCL")]
public class ForgeOpenClSharedTextureTests
{
    private const string Fill = """
        __kernel void fill_image(write_only image2d_t image, uint width, uint height) {
            size_t i = get_global_id(0);
            if (i >= (size_t)width * height) return;
            int2 p = (int2)(i % width, i / width);
            write_imagef(image, p, (float4)((float)p.x / (width - 1), (float)p.y / (height - 1), 0.25f, 1.0f));
        }
        """;

    [TestCase(false), TestCase(true), Apartment(ApartmentState.STA), NonParallelizable]
    public void ComputeWrittenImageCanBePublishedAndSampledByForgeWithoutCpuPixelUpload(bool validation)
    {
        if (!OperatingSystem.IsWindows() && !OperatingSystem.IsLinux()) Assert.Ignore("Windows or Linux Forge bridge required.");
        if (!NativeLibrary.TryLoad("Bifrost", out var library)) Assert.Ignore("Native Bifrost is unavailable.");
        NativeLibrary.Free(library);
        var selected = ComputeDeviceDescriptor.Enumerate().FirstOrDefault(d => d.AdvertisesExternalInterop);
        if (selected == null) Assert.Ignore("No matching interop-capable OpenCL device.");
        var errors = new ConcurrentQueue<string>();
        ForgeLogging.SetCallback(message => { if (message.Level >= ForgeLogLevel.Error) errors.Enqueue(message.Message); });
        try
        {
            using var graphics = ForgeContext.CreateVulkan(selected.Name, validation: validation);
            using var window = graphics.OpenWindow(new ForgeWindowOptions { Width = 256, Height = 256, Title = "OpenCL shared image probe" });
            var capabilities = graphics.GetDeviceInteropInfo();
            if (!capabilities.SupportsRgba8ImageExport || !capabilities.SupportsSemaphoreExport) Assert.Ignore("Vulkan external image or semaphore export is unavailable.");
            using var context = new ComputeContext(selected);
            using var device = new ComputeDevice(context);
            using var queue = new CommandQueue(device);
            using var program = ProgramCache.ForDevice(device).Acquire(Fill);
            using var kernel = program.CreateKernel("fill_image");
            using var mesh = graphics.CreateMesh(
                [new(new(-0.8f, -0.8f, -2), new(0, 0), new(0, 0, 1)),
                 new(new(0.8f, -0.8f, -2), new(1, 0), new(0, 0, 1)),
                 new(new(0.8f, 0.8f, -2), new(1, 1), new(0, 0, 1)),
                 new(new(-0.8f, 0.8f, -2), new(0, 1), new(0, 0, 1))], [0, 1, 2, 2, 3, 0]);
            var definition = RuneShaderDefinition.Parse(""""
                Shader "ExternalImageProbe"
                {
                    Pass "Forward"
                    {
                        Vertex = """
                            struct Input { [[vk::location(0)]] float3 position : POSITION; [[vk::location(1)]] float2 uv : TEXCOORD0; [[vk::location(2)]] float3 normal : NORMAL; };
                            struct Output { float4 position : SV_Position; [[vk::location(0)]] float2 uv : TEXCOORD0; };
                            [[vk::binding(0, 0)]] cbuffer FrameData { column_major float4x4 model; column_major float4x4 view; column_major float4x4 projection; float4 tint; };
                            Output main(Input input) { Output o; o.position = mul(projection, mul(view, mul(model, float4(input.position, 1)))); o.uv = input.uv; return o; }
                            """
                        Fragment = """
                            [[vk::binding(1, 0)]] Sampler2D tex;
                            float4 main([[vk::location(0)]] float2 uv : TEXCOORD0) : SV_Target { return tex.Sample(uv); }
                            """
                    }
                }
                """");
            using var material = graphics.CreateMaterial(definition, VulkanShaderCompilerLibraryFactory.CreateForgeCompiler());
            using var shared = new OpenClForgeTexture(graphics, device, 64, 64);
            Assert.Throws<InvalidOperationException>((Action)(() => shared.RetainTexture()));
            shared.BeginWrite(queue);
            kernel.SetArgs(shared.Image, shared.Width, shared.Height);
            kernel.Run1D(queue, 64 * 64, 64);
            shared.Publish();
            Assert.Throws<InvalidOperationException>((Action)(() => shared.Publish()));
            using var texture = shared.RetainTexture();
            material.SetTexture(texture);
            // The retained graphics allocation outlives all CL imports and OS export handles.
            shared.Dispose();
            var presented = 0;
            for (var index = 0; index < 6; ++index)
            {
                Assert.That(window.Update(), Is.True);
                using var frame = window.BeginFrame();
                if (frame == null) continue;
                frame.SetView(new ForgeView { ClearColor = new FVector4(0, 0, 0, 1) });
                frame.Draw(mesh, material);
                frame.Present();
                ++presented;
            }
            Assert.That(presented, Is.GreaterThan(0), "The texture must actually be submitted in a rendered frame.");
            TestContext.Out.WriteLine("Direct external image imported, compute-written, semaphore-published and submitted for Forge sampling.");
        }
        finally { ForgeLogging.SetCallback(null); }
        foreach (var error in errors) TestContext.Out.WriteLine(error);
        Assert.That(errors, Is.Empty, "Vulkan validation must remain clean across interop and teardown.");
    }

    [Test, Apartment(ApartmentState.STA), NonParallelizable]
    public void AbandonedAdaptersFinishComputeBeforeTheirNativeOwnersAreReleased()
    {
        if (!OperatingSystem.IsWindows() && !OperatingSystem.IsLinux()) Assert.Ignore("Windows or Linux Forge bridge required.");
        if (!NativeLibrary.TryLoad("Bifrost", out var library)) Assert.Ignore("Native Bifrost is unavailable.");
        NativeLibrary.Free(library);
        var selected = ComputeDeviceDescriptor.Enumerate().FirstOrDefault(d => d.AdvertisesExternalInterop);
        if (selected == null) Assert.Ignore("OpenCL interop is unavailable.");
        var errors = new ConcurrentQueue<string>();
        ForgeLogging.SetCallback(message => { if (message.Level >= ForgeLogLevel.Error) errors.Enqueue(message.Message); });
        try
        {
            using var graphics = ForgeContext.CreateVulkan(selected.Name, validation: true);
            using var window = graphics.OpenWindow(new ForgeWindowOptions { Width = 64, Height = 64, Title = "Interop finalizer probe" });
            using var context = new ComputeContext(selected);
            using var device = new ComputeDevice(context);
            using var queue = new CommandQueue(device);
            using var program = ProgramCache.ForDevice(device).Acquire(Fill);
            using var kernel = program.CreateKernel("fill_image");
            var abandoned = Enumerable.Range(0, 4).Select(_ => Abandon(graphics, device, queue, kernel)).ToArray();
            var completed = false;
            for (var attempt = 0; attempt < 100; ++attempt)
            {
                GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
                ForgeContext.DrainPendingReleases();
                if (abandoned.All(pair => !pair.Adapter.IsAlive && !pair.Writer.IsAlive)) { completed = true; break; }
                Thread.Sleep(20);
            }
            Assert.That(completed, Is.True, "Deferred cleanup must release both adapter and imported writer.");
            GC.WaitForPendingFinalizers();
            ForgeContext.DrainPendingReleases();
        }
        finally { ForgeLogging.SetCallback(null); }
        foreach (var error in errors) TestContext.Out.WriteLine(error);
        Assert.That(errors, Is.Empty);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (WeakReference Adapter, WeakReference Writer) Abandon(ForgeContext graphics, ComputeDevice device, CommandQueue queue, Kernel kernel)
    {
        var shared = new OpenClForgeTexture(graphics, device, 16, 16);
        shared.BeginWrite(queue);
        kernel.SetArgs(shared.Image, 16u, 16u);
        kernel.Run1D(queue, 256, 64);
        return (new WeakReference(shared), new WeakReference(shared.Image));
    }

    [Test, Apartment(ApartmentState.STA), NonParallelizable]
    public void RepeatedPublishedAndCancelledWritesDoNotAccumulateExportedNtHandles()
    {
        if (!OperatingSystem.IsWindows() && !OperatingSystem.IsLinux()) Assert.Ignore("Windows or Linux Forge bridge required.");
        if (!NativeLibrary.TryLoad("Bifrost", out var library)) Assert.Ignore("Native Bifrost is unavailable.");
        NativeLibrary.Free(library);
        var selected = ComputeDeviceDescriptor.Enumerate().FirstOrDefault(d => d.AdvertisesExternalInterop);
        if (selected == null) Assert.Ignore("OpenCL interop is unavailable.");
        using var graphics = ForgeContext.CreateVulkan(selected.Name, validation: true);
        using var window = graphics.OpenWindow(new ForgeWindowOptions { Width = 64, Height = 64, Title = "Interop lifetime probe" });
        using var context = new ComputeContext(selected);
        using var device = new ComputeDevice(context);
        using var queue = new CommandQueue(device);
        using var program = ProgramCache.ForDevice(device).Acquire(Fill);
        using var kernel = program.CreateKernel("fill_image");
        void Cycle(bool publish)
        {
            using var shared = new OpenClForgeTexture(graphics, device, 4, 4);
            shared.BeginWrite(queue);
            kernel.SetArgs(shared.Image, 4u, 4u);
            kernel.Run1D(queue, 16, 1);
            if (publish)
            {
                shared.Publish();
                using var texture = shared.RetainTexture();
            }
        }
        Cycle(true); Cycle(false);
        using var process = Process.GetCurrentProcess();
        var before = OperatingSystem.IsLinux() ? Directory.GetFiles("/proc/self/fd").Length : process.HandleCount;
        for (var i = 0; i < 16; ++i) Cycle(i % 2 == 0);
        process.Refresh();
        var after = OperatingSystem.IsLinux() ? Directory.GetFiles("/proc/self/fd").Length : process.HandleCount;
        TestContext.Out.WriteLine($"OS handle count before={before}, after={after}");
        Assert.That(after, Is.LessThanOrEqualTo(before + 8), "Each write exports three owned OS handles; none may accumulate per image.");
    }
}
