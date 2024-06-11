using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.StateProcessors;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

namespace IgdrasilEngine.Engine;

public static class IgdrasilEngine
{
    private static Window? _window;

    // TODO: Add task queue
    public static void Initialize(NativeWindowSettings settings)
    {
        _window = new Window(settings);
    }

    public static void SetWindowSize(Vector2i size)
    {
        if (_window == null)
            throw new Exception("Engine not initialized!");
        _window.Size = size;
    }
    public static void SetSize(Vector2i size)
    {
        if (_window == null)
            throw new Exception("Engine not initialized!");
        _window.ClientSize = size;
    }
    public static void SetWindowState(WindowState state)
    {
        if (_window == null)
            throw new Exception("Engine not initialized!");
        _window.WindowState = state;
    }


    public static void Start()
    {
        if (_window == null)
            throw new Exception("Engine not initialized!");
        _window.Start();
    }
    
    
    
    internal static GameWindow GetWindow()
    {
        if (_window == null)
            throw new Exception("Engine not initialized!");
        return _window;
    }
    public static RenderContext GetRenderContext()
    {
        if (_window == null)
            throw new Exception("Engine not initialized!");
        return _window.RenderContext;
    }

    public static float DeltaTime()
    {
        if (_window == null)
            throw new Exception("Engine not initialized!");
        return (float) _window.UpdateTime;
    }
}