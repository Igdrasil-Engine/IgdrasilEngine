using System.Diagnostics;
using Bifrost.Examples.Benchmarks;
using Bifrost.Examples.ForgeCube;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;
using IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;

var smoke = args.Contains("--smoke-test");
var validation = smoke || args.Contains("--validation");
var benchmark = args.Contains("--benchmark");
var verticalSync = args.Contains("--vsync");
var profile = args.Contains("--profile");
if (profile && !benchmark) throw new ArgumentException("--profile requires --benchmark.");
var presentMode = benchmark && !verticalSync ? ForgePresentMode.Immediate : ForgePresentMode.Automatic;
var framesInFlight = 2u;
var preferredImages = 3u;
var imagesIndex = Array.IndexOf(args, "--swapchain-images");
if (imagesIndex >= 0 && (imagesIndex + 1 >= args.Length || !uint.TryParse(args[imagesIndex + 1], out preferredImages) || preferredImages is < 1 or > 8))
    throw new ArgumentException("--swapchain-images needs an integer from 1 to 8.");
var flightIndex = Array.IndexOf(args, "--frames-in-flight");
if (flightIndex >= 0 && (flightIndex + 1 >= args.Length || !uint.TryParse(args[flightIndex + 1], out framesInFlight) || framesInFlight is < 1 or > 8))
    throw new ArgumentException("--frames-in-flight needs an integer from 1 to 8.");
var modeIndex = Array.IndexOf(args, "--present-mode");
if (modeIndex >= 0 && (modeIndex + 1 >= args.Length || !Enum.TryParse(args[modeIndex + 1], true, out presentMode) || !Enum.IsDefined(presentMode)))
    throw new ArgumentException("--present-mode needs Automatic, Immediate, Mailbox, Fifo or FifoRelaxed.");
string? gpu = null;
var gpuIndex = Array.IndexOf(args, "--gpu");
if (gpuIndex >= 0)
{
    if (gpuIndex + 1 >= args.Length || string.IsNullOrWhiteSpace(args[gpuIndex + 1]) || args[gpuIndex + 1].StartsWith("--"))
        throw new ArgumentException("--gpu needs a GPU name substring, for example --gpu 'RTX 3070'.");
    gpu = args[gpuIndex + 1];
}
if (benchmark && (smoke || args.Contains("--frames")))
    throw new ArgumentException("Use --benchmark separately from --smoke-test and --frames.");
var limit = smoke ? 120 : 0;
var countIndex = Array.IndexOf(args, "--frames");
if (countIndex >= 0 && (countIndex + 1 >= args.Length || !int.TryParse(args[countIndex + 1], out limit) || limit <= 0))
    throw new ArgumentException("--frames needs a positive integer.");
if (smoke && limit < 90) throw new ArgumentException("Smoke test requires at least 90 frames.");
var errors = 0;
ForgeLogging.SetCallback(message =>
{
    if (message.Level >= ForgeLogLevel.Error) Interlocked.Increment(ref errors);
    if (message.Level >= ForgeLogLevel.Warning) Console.Error.WriteLine(message.Message);
    else if (benchmark && (message.Message.StartsWith("Forge GPU:") || message.Message.StartsWith("Swapchain present mode:")))
        Console.WriteLine(message.Message);
});
try
{
    Run();
    if (errors != 0) throw new InvalidOperationException("Native validation reported errors.");
    return 0;
}
catch (Exception error) { Console.Error.WriteLine(error); return 1; }
finally { ForgeLogging.SetCallback(null); }

void Run()
{
    var scene = new BenchmarkScene(args);
    if (smoke && (scene.Objects != 1 || args.Contains("--mesh") || args.Contains("--scene")))
        throw new ArgumentException("Use --validation --frames for scene checks; --smoke-test checks the original cube lifecycle.");
    using var context = gpu is null ? ForgeContext.CreateVulkan(validation) : ForgeContext.CreateVulkan(gpu, validation);
    if (smoke)
    {
        Reject<ForgeException>(() => context.CreateMesh(CubeData.Vertices(), CubeData.Indices()));
        Reject<ForgeException>(() => context.OpenWindow(new ForgeWindowOptions { Width = 0 }));
        Reject<ArgumentOutOfRangeException>(() => context.OpenWindow(new ForgeWindowOptions { PreferredImageCount = 0 }));
        Reject<ArgumentOutOfRangeException>(() => context.OpenWindow(new ForgeWindowOptions { PresentMode = (ForgePresentMode)999 }));
        if (Marshal.SizeOf<ForgeVertex>() != 32 || Marshal.SizeOf<FMatrix4x4>() != 64)
            throw new InvalidOperationException("Interop data layout mismatch.");
    }
    using var window = context.OpenWindow(new ForgeWindowOptions { Title = $"Bifrost Forge — {scene.Name}", VerticalSync = verticalSync, PresentMode = presentMode, FramesInFlight = framesInFlight, PreferredImageCount = preferredImages });
    using var meshes = new ForgeSceneMeshes(context, scene);
    var mesh = meshes.Get(scene.Meshes[0]);
    using var texture = context.CreateTexture(64, 64, CubeData.Checkerboard());
    var shader = new RuneShaderDefinition(Path.Combine(AppContext.BaseDirectory, "cube.rune"));
    var compiler = VulkanShaderCompilerLibraryFactory.CreateForgeCompiler();
    using var material = context.CreateMaterial(shader, compiler, warning: Console.Error.WriteLine);
    material.SetTexture(texture);
    var camera = new ForgeView { View = scene.View, FarPlane = scene.FarPlane };
    if (smoke)
    {
        Reject<ForgeException>(() => context.CreateMesh(CubeData.Vertices(), [uint.MaxValue, 0, 1]));
        Task.Run(() => Reject<InvalidOperationException>(() => window.Update())).GetAwaiter().GetResult();
        Task.Run(() => Reject<InvalidOperationException>(() => mesh.Dispose())).GetAwaiter().GetResult();
        var abandoned = AbandonMesh(context);
        GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
        ForgeContext.DrainPendingReleases();
        if (abandoned.IsAlive) throw new InvalidOperationException("Abandoned resource remained rooted.");
        var abandonedFrame = AbandonFrame(window);
        if (abandonedFrame is not null)
        {
            GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
            // Update drains the owning thread's release queue before checking for an active frame.
            window.Update();
            if (abandonedFrame.IsAlive) throw new InvalidOperationException("Abandoned frame remained rooted.");
        }
        using var other = ForgeContext.CreateVulkan(validation);
        using var otherWindow = other.OpenWindow(new ForgeWindowOptions { Width = 128, Height = 128 });
        using var foreign = other.CreateTexture(64, 64, CubeData.Checkerboard());
        Reject<ArgumentException>(() => material.SetTexture(foreign));
        other.Dispose();
        Reject<ObjectDisposedException>(() => otherWindow.Update());
    }
    var clock = Stopwatch.StartNew();
    var frameTimes = benchmark ? new List<double>(100000) : null;
    var measurementStart = 0.0;
    var lastCompletion = 0.0;
    var stageTicks = new long[4];
    var rendered = 0; var resized = false; var minimized = false; var cancelled = false;
    while (limit == 0 || rendered < limit)
    {
        var t0 = profile ? Stopwatch.GetTimestamp() : 0;
        if (!window.Update()) break;
        var t1 = profile ? Stopwatch.GetTimestamp() : 0;
        if (benchmark && measurementStart > 0 && lastCompletion - measurementStart >= 10) break;
        if (benchmark && clock.Elapsed.TotalSeconds > 30) throw new TimeoutException("Benchmark could not acquire enough frames.");
        if (limit != 0 && clock.Elapsed > TimeSpan.FromSeconds(30)) throw new TimeoutException("Frame limit timed out.");
        if (smoke && rendered == 30 && !resized) { window.SetSize(800, 600); resized = true; }
        if (smoke && rendered == 60 && !minimized)
        {
            window.SetMinimized(true); window.Update();
            using (var suspended = window.BeginFrame())
                if (suspended is not null) throw new InvalidOperationException("Minimized window did not suspend.");
            window.SetMinimized(false); minimized = true;
        }
        using var frame = window.BeginFrame();
        var t2 = profile ? Stopwatch.GetTimestamp() : 0;
        if (frame is null) { Thread.Sleep(10); continue; }
        if (smoke && rendered == 3 && !cancelled) { cancelled = true; continue; }
        frame.SetView(camera);
        var seconds = (float)clock.Elapsed.TotalSeconds;
        var poseTime = scene.Static ? 0.75f : seconds;
        var transform = scene.Groups[0].Transform(0, poseTime);
        if (smoke && rendered == 1)
        {
            Reject<ForgeException>(() => window.BeginFrame());
            Reject<ForgeException>(() => frame.SetView(camera with { NearPlane = -1 }));
        }
        if (smoke && rendered == 40)
        {
            // The same descriptor slot must switch to a temporary texture, retain
            // it through submission, then switch back on the slot's next reuse.
            using var replacement = context.CreateTexture(1, 1, [0, 255, 0, 255]);
            material.SetTexture(replacement);
            frame.Draw(mesh, material, transform);
            material.SetTexture(texture);
        }
        else
        {
            foreach (var group in scene.Groups)
            {
                var groupMesh = meshes.Get(group.Mesh);
                for (var i = 0; i < group.Count; i++)
                    frame.Draw(groupMesh, material, group.Transform(i, poseTime));
            }
        }
        if (smoke && rendered == 10)
        {
            using var temporary = context.CreateMesh(CubeData.Vertices(), CubeData.Indices());
            frame.Draw(temporary, material, transform);
        }
        if (smoke && rendered == 15)
        {
            using var temporaryTexture = context.CreateTexture(64, 64, CubeData.Checkerboard());
            var copiedShaders = compiler.Compile(shader);
            using var temporaryMaterial = context.CreateMaterial(copiedShaders);
            Array.Clear(copiedShaders.Vertex.Code); Array.Clear(copiedShaders.Fragment.Code);
            temporaryMaterial.SetTexture(temporaryTexture);
            frame.Draw(mesh, temporaryMaterial, transform);
        }
        if (smoke && rendered == 20)
        {
            using var temporary = context.CreateTexture(64, 64, CubeData.Checkerboard());
            material.SetTexture(temporary); material.SetBaseColor(new FVector4(0.8f, 1, 0.9f, 1));
            frame.Draw(mesh, material, transform);
            material.SetTexture(texture); material.SetBaseColor(FVector4.One);
        }
        var t3 = profile ? Stopwatch.GetTimestamp() : 0;
        frame.Present();
        var t4 = profile ? Stopwatch.GetTimestamp() : 0;
        if (smoke && rendered == 1) Reject<ObjectDisposedException>(() => frame.Present());
        rendered++;
        if (benchmark)
        {
            var now = clock.Elapsed.TotalSeconds;
            if (measurementStart == 0 && now >= 2)
                measurementStart = lastCompletion = now;
            else if (measurementStart > 0)
            {
                frameTimes!.Add((now - lastCompletion) * 1000);
                if (profile)
                {
                    stageTicks[0] += t1 - t0; stageTicks[1] += t2 - t1;
                    stageTicks[2] += t3 - t2; stageTicks[3] += t4 - t3;
                }
                lastCompletion = now;
            }
        }
    }
    if (smoke && (!resized || !minimized || !cancelled || rendered != limit)) throw new InvalidOperationException("Incomplete smoke run.");
    window.Close();
    if (benchmark)
    {
        if (frameTimes!.Count == 0 || lastCompletion - measurementStart < 10)
            throw new InvalidOperationException("Benchmark interrupted before completing its measurement interval.");
        var elapsed = lastCompletion - measurementStart;
        frameTimes.Sort();
        double Percentile(double p) => frameTimes[(int)Math.Ceiling(p * frameTimes.Count) - 1];
        Console.WriteLine(FormattableString.Invariant($"Benchmark: {frameTimes.Count} frames / {elapsed:F3} s; {frameTimes.Count / elapsed:F1} FPS; mean {elapsed * 1000 / frameTimes.Count:F3} ms; p50 {Percentile(0.5):F3} ms; p95 {Percentile(0.95):F3} ms; p99 {Percentile(0.99):F3} ms."));
        Console.WriteLine($"Window: 960x640; mode request {presentMode}; VSync option {(verticalSync ? "on" : "off")} (Automatic only); validation {(validation ? "on" : "off")}; 2 s warmup; {scene.Objects} indexed draws; {framesInFlight} frames in flight.");
        if (profile)
        {
            var msPerTickPerFrame = 1000.0 / Stopwatch.Frequency / frameTimes.Count;
            Console.WriteLine(FormattableString.Invariant($"CPU wall time per frame: Update {stageTicks[0] * msPerTickPerFrame:F4} ms; BeginFrame {stageTicks[1] * msPerTickPerFrame:F4} ms; Prepare/Draw {stageTicks[2] * msPerTickPerFrame:F4} ms; Present (record/submit/present) {stageTicks[3] * msPerTickPerFrame:F4} ms."));
        }
    }
    Console.WriteLine($"C# Bifrost Forge: {rendered} frames; {(smoke ? "interop/lifetime/resize checks passed" : "completed")}.");
}

static void Reject<T>(Action action) where T : Exception
{
    try { action(); } catch (T) { return; }
    throw new InvalidOperationException($"Expected {typeof(T).Name}.");
}

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference AbandonMesh(ForgeContext context) => new(context.CreateMesh(CubeData.Vertices(), CubeData.Indices()));

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference? AbandonFrame(ForgeWindow window)
{
    var frame = window.BeginFrame();
    return frame is null ? null : new WeakReference(frame);
}
