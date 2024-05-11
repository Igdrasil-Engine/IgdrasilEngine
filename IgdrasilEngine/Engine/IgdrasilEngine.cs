using IgdrasilEngine.Engine.Events;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.SceneManagement;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace IgdrasilEngine.Engine;

public static class IgdrasilEngine
{
    private static GameWindow? _window;
    private static RenderContext _context;

    private static float _deltaTime;

    
    public static void Initialize(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
    {
        _context = new RenderContext();
        OpenWindow(gameWindowSettings, nativeWindowSettings);
    }
    public static void OpenWindow(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
    {
        _window?.Close();
        
        _window = new GameWindow(gameWindowSettings, nativeWindowSettings);
        _context.Target = _window;
        
        ReopenWindow();
        _window.UpdateFrame += Update;
    }
    

    public static void Start()
    {
        if (Properties.TryGet<string>("StartScene", out var scene))
            SceneManager.Load(scene);
        else SceneManager.Load(Properties.Get<int>("StartSceneID"));

        _window?.Run();
    }
    private static void Update(FrameEventArgs obj)
    {
        _window.ProcessEvents(_deltaTime);
        var start = DateTime.Now.Ticks;

        if (SceneManager.Current != null)
            SceneManager.Current.Update();
            
        _window.SwapBuffers();
            
        Input.AfterUpdate();
        var end = DateTime.Now.Ticks;
        _deltaTime = (start - end) * 1E-07F;
    }
    
    
    
    internal static GameWindow? GetRenderWindow()
    {
        return _window;
    }
    public static NativeWindow? GetWindow()
    {
        return _window;
    }
    public static RenderContext GetRenderContext()
    {
        return _context;
    }

    public static float DeltaTime()
    {
        return _deltaTime;
    }

    public static event GameAction ReopenWindow = Input.Initialize;
}