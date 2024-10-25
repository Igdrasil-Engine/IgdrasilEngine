using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Loaders;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Input;
using IgdrasilEngine.Engine.Runtime;
using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.ResourceTree;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine;

public static class IgdrasilEngine
{
    public static ResourceTree<object> Resources { get; } = new(null);
    public static GameWindow? Window { get; private set; }
    public static IRenderContext? Context => Window?.Context;
    
    public static void Initialize(WindowOptions options, RenderEngine engine, int threads)
    {
        Window = new GameWindow(options, engine);
        TaskManager.Initialize(threads);
        TaskManager.Start();
    }

    public static void Start(string startScene, bool hideConsole = true)
    {
        if (Window == null) return;
        if (hideConsole) CLI.Hide();
        // TaskManager.AddTask(Window.GetTask());
        // TaskManager.Start();
        
        if (!SceneManager.LoadCopy(startScene) && !SceneManager.LoadCopy(0))
        // if (!SceneManager.Load(startScene) && !SceneManager.Load(0))
            throw new ApplicationException("Scene list is empty!");
        
        Window.Update += delta =>
        {
            TaskManager.Update();
            SceneManager.Current?.Update((float) delta);
            InputSystem.UpdateSystem();
            TaskManager.Wait();
        };
        Window.Closing += () =>
        {
            TaskManager.Stop();
            SceneManager.Clear();
            Resources.Clear();
        };
        Window.Run();
    }

    public static void Exit()
    {
        Window?.Close();
    }

    public static void LoadShader(string name, IReadOnlyList<ShaderScript> shaders)
    {
        AddLoadingTask(new ShaderLoadingTask(name, shaders));
    }
    public static void LoadShader(string name, CompiledShaderProgram shader)
    {
        AddLoadingTask(new RawShaderLoadingTask(name, shader));
    }

    public static void LoadTexture(string name, RawImage image)
    {
        AddLoadingTask(new TextureLoadingTask(name, image));
    }

    public static void AddLoadingTask(GraphicsLoadingTask task)
    {
        Window?.Loaders.Add(task);
        if (Context != null)
            task.Load();
    }
    public static void RemoveLoadingTask(GraphicsLoadingTask task)
    {
        Window?.Loaders.Remove(task);
    }
}