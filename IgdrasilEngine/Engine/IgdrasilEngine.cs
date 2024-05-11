using IgdrasilEngine.Engine.Events;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.SceneManagement;
using OpenTK.Windowing.Desktop;
using SFML.Graphics;
using SFML.Window;

namespace IgdrasilEngine.Engine;

public static class IgdrasilEngine
{
    private static RenderWindow? _window;
    private static RenderContext _context;

    private static float _deltaTime;

        
    public static void Initialize(VideoMode mode, string title, Styles style, ContextSettings settings)
    {
        _context = new RenderContext();
        OpenWindow(mode, title, style, settings);
    }

    public static void OpenWindow(VideoMode mode, string title, Styles styles)
    {
        OpenWindow(mode, title, styles, new ContextSettings(0, 0));
    }
    public static void OpenWindow(VideoMode mode, string title, Styles styles, ContextSettings settings)
    {
        _window?.Close();
            
        _window = new RenderWindow(mode, title, styles, settings);
        _context.Target = _window;
        
        ReopenWindow();
    }
    

    public static void Start()
    {
        if (Properties.TryGet<string>("StartScene", out var scene))
            SceneManager.Load(scene);
        else SceneManager.Load(Properties.Get<int>("StartSceneID"));
        
        if (_window == null) return;
        while (_window.IsOpen)
        {
            _window.DispatchEvents();
            var start = DateTime.Now.Ticks;

            if (SceneManager.Current != null)
                SceneManager.Current.Update();
            
            _window.Display();
            
            Input.AfterUpdate();
            var end = DateTime.Now.Ticks;
            _deltaTime = (start - end) * 1E-07F;
        }
    }
    
    internal static RenderWindow? GetRenderWindow()
    {
        return _window;
    }
    public static Window? GetWindow()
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