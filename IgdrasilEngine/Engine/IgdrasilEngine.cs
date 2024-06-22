using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Runtime;
using IgdrasilEngine.Engine.SceneManagement;
using Veldrid;
using Veldrid.StartupUtilities;

namespace IgdrasilEngine.Engine;

public static class IgdrasilEngine
{
    public static GameWindow Window { get; private set; }

    public static void Initialize(
        WindowCreateInfo info, 
        GraphicsBackend backend, 
        GraphicsDeviceOptions options)
    {
        Window = new GameWindow(info, backend, options);
    }

    public static void Start()
    {
        // TaskManager.AddTask(Window.GetTask());
        // TaskManager.Start();

        Window.Update += () => SceneManager.Current?.Update();
        Window.Run();
    }
    
    
}