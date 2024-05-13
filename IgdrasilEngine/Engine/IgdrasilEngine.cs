using System.Drawing;
using IgdrasilEngine.Engine.Events;
using IgdrasilEngine.Engine.Graphics.StateProcessors;
using IgdrasilEngine.Engine.SceneManagement;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

namespace IgdrasilEngine.Engine;

public static class IgdrasilEngine
{
    private static GameWindow _window;
    private static RenderContext _context;

    public static void Initialize(NativeWindowSettings settings)
    {
        _window = new GameWindow(GameWindowSettings.Default, settings);
        GL.Enable(EnableCap.DepthTest);
        GL.Enable(EnableCap.Blend);
        _context = new WindowRenderContext();
        _context.Viewport = new Vector2i(_window.ClientSize.X, _window.ClientSize.Y);
        var aspect = (float) _window.ClientSize.Y / _window.ClientSize.X;
        _context.View = new Box3(
            -1, -aspect, -1000, 
            1, aspect, 1000
        );
        
        _window.UpdateFrame += Update;
        _window.RenderFrame += Update;
        _window.FramebufferResize += e =>
        {
            GL.Viewport(0, 0, e.Width, e.Height);
            if (e.Width == 0 || e.Height == 0) return;
            _context.Viewport = new Vector2i(e.Width, e.Height);
            aspect = (float) e.Height / e.Width;
            _context.View = new Box3(
                -1, -aspect, 0, 
                1, aspect, 1000
            );
        };
        
        Input.Initialize();
    }

    public static void SetWindowSize(Vector2i size)
    {
        _window.Size = size;
    }
    public static void SetSize(Vector2i size)
    {
        _window.ClientSize = size;
    }
    public static void SetWindowState(WindowState state)
    {
        _window.WindowState = state;
    }


    public static void Start()
    {
        if (Properties.TryGet<string>("StartScene", out var scene))
            SceneManager.Load(scene);
        else SceneManager.Load(Properties.Get<int>("StartSceneID"));

        _window.Run();
        _window.Dispose();
    }
    
    private static void Update(FrameEventArgs obj)
    {
        if (SceneManager.Current != null)
            SceneManager.Current.Update();
            
        _context.Display();
        _window.SwapBuffers();
        Input.AfterUpdate();
    }
    
    
    
    internal static GameWindow GetWindow()
    {
        return _window;
    }
    public static RenderContext GetRenderContext()
    {
        return _context;
    }

    public static float DeltaTime()
    {
        return (float) _window.TimeSinceLastUpdate();
    }
}