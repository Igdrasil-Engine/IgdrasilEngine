using System.Diagnostics;
using Bifrost.Examples.Benchmarks;
using Bifrost.Examples.LegacyCube;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Silk.NET.OpenGL;

var benchmark = args.Contains("--benchmark");
var vsync = args.Contains("--vsync");
var capture = args.Contains("--capture");
var captured = false;
var expectedIndex = Array.IndexOf(args, "--expect-gpu");
if (expectedIndex >= 0 && (expectedIndex + 1 >= args.Length || args[expectedIndex + 1].StartsWith("--")))
    throw new ArgumentException("--expect-gpu needs a GPU-name substring.");
var expectedGpu = expectedIndex < 0 ? null : args[expectedIndex + 1];
var scene = new BenchmarkScene(args);

OpenGL.Initialize();
Igdrasil.InitializeWindow(new WindowOptions
{
    Title = $"IgdrasilRender — {scene.Name}", Size = new IVector2(960, 640),
    Engine = "OpenGL", VSync = vsync, FramesPerSecond = 0, UpdatesPerSecond = 0,
    PreferredDepthBufferBits = 32, Samples = 0
});
var game = Igdrasil.Window ?? throw new InvalidOperationException("Window was not created.");
Igdrasil.LoadShader("BenchmarkCube", new ShaderScript[]
{
    new(ShaderType.VertexShader, File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "cube.vert"))),
    new(ShaderType.FragmentShader, File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "cube.frag")))
});
var image = new RawImage(64, 64, CubeData.Checkerboard());
image.Parameters.Add(new(TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear));
image.Parameters.Add(new(TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear));
image.Parameters.Add(new(TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat));
image.Parameters.Add(new(TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat));
Igdrasil.LoadTexture("Checker", image);

var meshes = new Dictionary<BenchmarkMesh, LegacySceneMesh>();
Material? material = null;
var clock = new Stopwatch();
var samples = new List<double>(100000);
double start = 0, last = 0;
var completed = false;
Exception? failure = null;
GL? diagnosticApi = null;

game.OnLoad += () =>
{
    try { LoadResources(); }
    catch (Exception error) { failure = error; game.Window.Close(); }
};
void LoadResources()
{
    var context = game.Context ?? throw new InvalidOperationException("Missing legacy render context.");
    var diagnostics = diagnosticApi = GL.GetApi(game.Window);
    var initialError = diagnostics.GetError();
    if (initialError != GLEnum.NoError) Console.WriteLine($"OpenGL initialization diagnostic: {initialError}");
    var renderer = diagnostics.GetStringS(StringName.Renderer);
    Console.WriteLine($"Legacy GPU: {renderer}; OpenGL {diagnostics.GetStringS(StringName.Version)}");
    unsafe
    {
        var address = game.Window.GLContext!.GetProcAddress("wglGetSwapIntervalEXT");
        var setAddress = game.Window.GLContext.GetProcAddress("wglSwapIntervalEXT");
        if (address != 0 && setAddress != 0)
        {
            if (((delegate* unmanaged[Stdcall]<int, int>)setAddress)(vsync ? 1 : 0) == 0)
                throw new InvalidOperationException("The driver rejected the explicit OpenGL swap interval.");
            var interval = ((delegate* unmanaged[Stdcall]<int>)address)();
            Console.WriteLine($"OpenGL swap interval: {interval}");
            if (benchmark && interval != (vsync ? 1 : 0))
                throw new InvalidOperationException("The actual OpenGL swap interval differs from the requested benchmark policy.");
        }
        else if (benchmark) throw new NotSupportedException("Cannot verify the OpenGL swap interval on this driver.");
    }
    if (!CheckGl("adapter diagnostics")) return;
    if (expectedGpu is not null && !renderer.Contains(expectedGpu, StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException($"Expected GPU '{expectedGpu}', actual '{renderer}'. Select this executable's GPU in Windows graphics settings.");
    diagnostics.Viewport(0, 0, 960, 640);
    diagnostics.Disable(EnableCap.Blend);
    // Match Forge's sRGB texture; the legacy adapter itself only allocates RGBA textures.
    context.GetTextureBuffer()["Checker"].Bind();
    diagnostics.TexImage2D<byte>(TextureTarget.Texture2D, 0, InternalFormat.Srgb8Alpha8,
        64, 64, 0, PixelFormat.Rgba, PixelType.UnsignedByte, image.Data);
    diagnostics.Enable(EnableCap.FramebufferSrgb);
    if (!CheckGl("sRGB texture and framebuffer")) return;
    context.SetDepthTest(true);
    context.ClearColor(new FVector4(0.015f, 0.02f, 0.035f, 1));
    foreach (var mesh in scene.Meshes) meshes.Add(mesh, new LegacySceneMesh(context, mesh));
    if (!CheckGl("vertex/index buffers and attributes")) return;
    material = new Material("BenchmarkCube");
    var view = scene.View;
    var near = 0.1f; var far = scene.FarPlane;
    var f = 1f / MathF.Tan(50 * MathF.PI / 360);
    var projection = new FMatrix4x4(f / 1.5f, 0, 0, 0, 0, f, 0, 0,
        0, 0, -(far + near) / (far - near), -2 * far * near / (far - near), 0, 0, -1, 0);
    material.SetValue("view", view, true);
    material.SetValue("projection", projection, true);
    material.SetValue("tint", FVector4.One);
    material.SetValue("colorTexture", 0);
    var setupError = diagnostics.GetError();
    if (setupError != GLEnum.NoError)
    {
        failure = new InvalidOperationException($"OpenGL resource setup failed: {setupError}.");
        game.Window.Close();
    }
    clock.Start();
}
game.OnRender += (context, _) =>
{
    if (failure is not null) return;
    context.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
    var seconds = scene.Static ? 0.75f : (float)clock.Elapsed.TotalSeconds;
    context.SetActiveTexture(TextureUnit.Texture0);
    context.GetTextureBuffer()["Checker"].Bind();
    foreach (var group in scene.Groups)
    {
        var mesh = meshes[group.Mesh]; mesh.Bind();
        for (var i = 0; i < group.Count; i++)
        {
            material!.SetValue("model", group.Transform(i, seconds), true);
            if (!material.Apply()) throw new InvalidOperationException("Legacy material was not applied.");
            context.DrawElements(PrimitiveType.Triangles, 0, mesh.IndexCount, DrawElementsType.UnsignedInt);
        }
    }
    if (capture && !captured && clock.Elapsed.TotalSeconds >= 0.75)
    {
        var diagnostics = diagnosticApi!;
        var pixels = new byte[960 * 640 * 4];
        diagnostics.ReadPixels<byte>(0, 0, 960, 640, PixelFormat.Rgba, PixelType.UnsignedByte, pixels);
        var error = diagnostics.GetError();
        if (error != GLEnum.NoError)
        {
            failure = new InvalidOperationException($"OpenGL error after first cube draw: {error}.");
            game.Window.Close();
            return;
        }
        // OpenGL readback starts at the bottom row; image encoders start at the top.
        var row = new byte[960 * 4];
        for (var y = 0; y < 320; y++)
        {
            var upper = y * row.Length; var lower = (639 - y) * row.Length;
            Array.Copy(pixels, upper, row, 0, row.Length);
            Array.Copy(pixels, lower, pixels, upper, row.Length);
            Array.Copy(row, 0, pixels, lower, row.Length);
        }
        using var output = File.Create(Path.Combine(AppContext.BaseDirectory, "cube.png"));
        new RawImage(960, 640, pixels).SavePng(output);
        captured = true;
        Console.WriteLine($"Scene readback saved to {output.Name}");
        if (benchmark) clock.Restart(); // Readback and file writing are outside warmup/measurement.
        else { DisposeMeshes(); game.Window.Close(); }
    }
};
// GameWindow's existing Render handler has already drawn and called SwapBuffers here.
game.Window.Render += _ =>
{
    if (!benchmark) return;
    var now = clock.Elapsed.TotalSeconds;
    if (start == 0 && now >= 2) start = last = now;
    else if (start > 0) { samples.Add((now - last) * 1000); last = now; }
    if (start > 0 && last - start >= 10)
    {
        completed = true;
        DisposeMeshes();
        game.Window.Close();
    }
    else if (now > 30) throw new TimeoutException("Legacy benchmark timed out.");
};
try { game.Run(); }
catch (Exception error) { failure = error; }
finally { DisposeMeshes(); game.Window.Dispose(); }
if (failure is not null) { Console.Error.WriteLine(failure); return 1; }
if (benchmark)
{
    if (!completed) { Console.Error.WriteLine("Legacy benchmark interrupted."); return 1; }
    samples.Sort();
    double Percentile(double p) => samples[(int)Math.Ceiling(p * samples.Count) - 1];
    var elapsed = last - start;
    Console.WriteLine(FormattableString.Invariant($"Legacy benchmark: {samples.Count} frames / {elapsed:F3} s; {samples.Count / elapsed:F1} FPS; mean {elapsed * 1000 / samples.Count:F3} ms; p50 {Percentile(0.5):F3} ms; p95 {Percentile(0.95):F3} ms; p99 {Percentile(0.99):F3} ms."));
    Console.WriteLine($"960x640; VSync {(vsync ? "on" : "off")}; 2 s warmup; {scene.Objects} indexed draws; GameWindow + Material + IRenderContext; no ECS.");
}
return 0;

bool CheckGl(string stage)
{
    var error = diagnosticApi!.GetError();
    if (error == GLEnum.NoError) return true;
    failure = new InvalidOperationException($"OpenGL {stage}: {error}.");
    game.Window.Close();
    return false;
}

void DisposeMeshes()
{
    foreach (var mesh in meshes.Values) mesh.Dispose();
    meshes.Clear();
}
