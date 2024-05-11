using IgdrasilEngine.Engine.Events;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Render.Systems;
using IgdrasilEngine.Engine.SceneManagement;
using OpenTK.Graphics.ES11;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Monitor = System.Threading.Monitor;

namespace IgdrasilEngine.Engine;

public static class IgdrasilEngine
{
    private static GameWindow _window;
    private static RenderContext _context;

    private static float _deltaTime;

//  !!WIP!! NO CODE BETWEEN OPENGL AND RENDER CORE !!WIP!! 
    public static void Initialize(NativeWindowSettings settings)
    {
        _context = new RenderContext();
        _window = new GameWindow(GameWindowSettings.Default, settings);
        
        _window.UpdateFrame += Update;
        _window.RenderFrame += Update;
        _window.FramebufferResize += e => GL.Viewport(0, 0, e.Width, e.Height);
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
        _context.Clear();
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
        return (float) _window.UpdateTime;
    }
}