using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Loaders;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.SceneManagement;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine;

public static class IgdrasilEngine
{
    public static GameWindow Window { get; private set; }
    
    public static void Initialize(WindowOptions options, RenderEngine engine)
    {
        Window = new GameWindow(options, engine);
    }

    public static void Start(string startScene)
    {
        // TaskManager.AddTask(Window.GetTask());
        // TaskManager.Start();

        if (!SceneManager.Load(startScene) && !SceneManager.Load(0))
            throw new ApplicationException("Scene list is empty!");
        
        Window.Update += delta =>
        {
            SceneManager.Current?.Update((float) delta);
        };
        Window.Run();
    }

    public static void LoadShader(string name, IReadOnlyList<ShaderScript> shaders)
    {
        Window.Loaders.Add(new ShaderLoadingTask(name, shaders));
    }

    public static void LoadTexture(string name, IReadOnlyList<ShaderScript> shaders)
    {
        Window.Loaders.Add(new ShaderLoadingTask(name, shaders));
    }
}