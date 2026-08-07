using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Projections;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Render.Pipeline;
using Silk.NET.OpenGL;
using EngineOpenGL = IgdrasilEngine.Engine.Graphics.OpenGL;

namespace IgdrasilEngine.Testing.Visual;

public sealed class EngineVisualTestRunner
{
    public static EngineVisualFrame RenderSingleFrame(
        EngineVisualTestOptions options,
        Action? onLoad = null,
        Action<Viewport, float>? onRender = null)
    {
        var frames = CreateTestSession(
            options,
            onLoad,
            (viewport, dt) =>
            {
                onRender?.Invoke(viewport, dt);
                Igdrasil.Exit();
            }
        );
        var frame = frames.First();
        EngineVisualAssert.FrameWasRendered(frame);
        return frame;
    }

    public static IEnumerable<EngineVisualFrame> CreateTestSession(
        EngineVisualTestOptions options,
        Action? onLoad = null,
        Action<Viewport, float>? onRender = null,
        Action<float>? onUpdate = null)
    {
        List<EngineVisualFrame> frames = [];

        EnsureRenderEngine(options.Engine);
        if (options.OnlyLatestLog)
            ResetLatestLog();

        Igdrasil.InitializeWindow(new WindowOptions
        {
            Engine = options.Engine,
            IsVisible = options.IsVisible,
            Size = options.WindowSize,
            FramesPerSecond = options.FramesPerSecond,
            UpdatesPerSecond = options.UpdatesPerSecond,
            VSync = options.VSync,
            Title = options.Title
        }, renderThreads: 1, onlyLatestLog: options.OnlyLatestLog);

        Igdrasil.Window!.OnLoad += () => onLoad?.Invoke();
        Igdrasil.OnUpdate += dt => onUpdate?.Invoke(dt);

        Igdrasil.Window.OnRender += (_, delta) =>
        {
            var viewport = CreateViewport(options);

            if (options.ClearBeforeRender)
                Igdrasil.Context!.ClearColor(options.ClearColor);

            viewport.StartRender();
            onRender?.Invoke(viewport, delta);
            frames.Add((options.FrameReader ?? ReadFrame).Invoke(options.WindowSize));
        };

        Igdrasil.Start(hideConsole: false, sendExceptions: false);
    
        foreach (var frame in frames)
            EngineVisualAssert.FrameWasRendered(frame);
        return frames;
    }
    

    public static EngineVisualFrame RenderPipelineFrame(
        EngineVisualTestOptions options,
        Action? onLoad = null)
    {
        return RenderSingleFrame(
            options,
            onLoad,
            RenderPipeline.Render);
    }

    public static Viewport CreateViewport(EngineVisualTestOptions options)
    {
        return new Viewport(
            CameraProjections.Orthographic,
            options.WindowSize,
            options.ViewportDepth,
            options.ViewportNear,
            options.ViewportFar);
    }

    private static void EnsureRenderEngine(string engine)
    {
        if (engine == "OpenGL" && !GameWindow.RenderEngines.Contains("OpenGL"))
            EngineOpenGL.Initialize();
    }

    private static void ResetLatestLog()
    {
        Directory.CreateDirectory("logs");

        var latestLog = Path.Combine("logs", "latest.log");
        try
        {
            if (File.Exists(latestLog))
                File.Delete(latestLog);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    private static unsafe EngineVisualFrame ReadFrame(IVector2 size)
    {
        var data = new byte[size.X * size.Y * 4];
        var gl = GL.GetApi(Igdrasil.Window!.Window);
        gl.Finish();

        fixed (byte* ptr = data)
            gl.ReadPixels(0, 0, (uint)size.X, (uint)size.Y, GLEnum.Rgba, GLEnum.UnsignedByte, ptr);

        return new EngineVisualFrame(size, data);
    }
}
