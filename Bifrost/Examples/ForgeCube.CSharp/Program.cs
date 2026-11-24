using System.Diagnostics;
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
    using var context = ForgeContext.CreateVulkan(validation);
    if (smoke)
    {
        Reject<ForgeException>(() => context.CreateMesh(CubeData.Vertices(), CubeData.Indices()));
        Reject<ForgeException>(() => context.OpenWindow(new ForgeWindowOptions { Width = 0 }));
        if (Marshal.SizeOf<ForgeVertex>() != 32 || Marshal.SizeOf<FMatrix4x4>() != 64)
            throw new InvalidOperationException("Interop data layout mismatch.");
    }
    using var window = context.OpenWindow(new ForgeWindowOptions { Title = "Bifrost Forge — C# cube", VerticalSync = verticalSync });
    using var mesh = context.CreateMesh(CubeData.Vertices(), CubeData.Indices());
    using var texture = context.CreateTexture(64, 64, CubeData.Checkerboard());
    var shader = new RuneShaderDefinition(Path.Combine(AppContext.BaseDirectory, "cube.rune"));
    var compiler = VulkanShaderCompilerLibraryFactory.CreateForgeCompiler();
    using var material = context.CreateMaterial(shader, compiler, warning: Console.Error.WriteLine);
    material.SetTexture(texture);
    var view = FMatrix4x4.Identity;
    FMatrix4x4.Translate(ref view, new FVector3(0, 0, -5));
    var camera = new ForgeView { View = view };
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
    var rendered = 0; var resized = false; var minimized = false; var cancelled = false;
    while ((limit == 0 || rendered < limit) && window.Update())
    {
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
        if (frame is null) { Thread.Sleep(10); continue; }
        if (smoke && rendered == 3 && !cancelled) { cancelled = true; continue; }
        frame.SetView(camera);
        var seconds = (float)clock.Elapsed.TotalSeconds;
        var transform = FMatrix4x4.Identity;
        FMatrix4x4.RotateY(ref transform, seconds * 0.73f);
        FMatrix4x4.RotateX(ref transform, seconds * 0.47f);
        if (smoke && rendered == 1)
        {
            Reject<ForgeException>(() => window.BeginFrame());
            Reject<ForgeException>(() => frame.SetView(camera with { NearPlane = -1 }));
        }
        frame.Draw(mesh, material, transform);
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
        frame.Present();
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
        Console.WriteLine($"Window: 960x640; VSync {(verticalSync ? "on" : "off (requested)")}; validation {(validation ? "on" : "off")}; 2 s warmup; 1 indexed textured cube; 2 frames in flight.");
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
