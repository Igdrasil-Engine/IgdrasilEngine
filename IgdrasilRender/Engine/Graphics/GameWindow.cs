using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Runtime.Task;
using Silk.NET.Windowing;
using static Silk.NET.Windowing.Window;

namespace IgdrasilEngine.Engine.Graphics;


public class GameWindow
{
    private static readonly Dictionary<string, Func<List<GraphicsLoadingTask>, IGraphicsPipeline>> Pipelines = new();
    public static void AddRenderEngine(string name, Func<List<GraphicsLoadingTask>, IGraphicsPipeline> factory) => Pipelines.Add(name, factory);
    public static void RemoveRenderEngine(string name) => Pipelines.Remove(name);
    public static IReadOnlyCollection<string> RenderEngines => Pipelines.Keys;

    private string _engine;
    private IGraphicsPipeline? _pipeline;
    private bool _loaded;

    public IRenderContext? Context => _pipeline?.Context; 
    public IWindow Window { get; }
    public event Action<double>? Update;
    public event Action? Closing;
    

    public string Engine
    {
        get => _engine;
        set
        {
            Igdrasil.Logger.Info("Changing render engine...");
            _pipeline?.Cleanup();
            _engine = value;

            if (Pipelines.TryGetValue(_engine, out var pipeline))
            {
                _pipeline = pipeline.Invoke(Igdrasil.GraphicsLoadersWritable);
                Igdrasil.Logger.Info($"Render Engine: {_engine}");
            }
            else Igdrasil.Logger.Info($"Render Engine not found: {_engine}");

            if (_loaded) OnLoadCall();
            Igdrasil.Logger.Info("Render engine changed!");
        }
    }

    public GameWindow(WindowOptions options)
    {
        Engine = options.Engine;
        var silkOptions = options.SilkOptions;
        OnInit(ref silkOptions);
        Window = Create(silkOptions);
        Window.Load += OnLoadCall;
        Window.Render += OnRenderCall;
        Window.Update += dt => Update?.Invoke(dt);
        Window.Closing += () =>
        {
            _pipeline?.Cleanup();
            Closing?.Invoke();
        };
    }
    
    public void Run()
    {
        Window.IsVisible = true;
        Window.Run();
    }

    private void OnInit(ref Silk.NET.Windowing.WindowOptions options) => 
        _pipeline?.OnInit(ref options);

    private void OnLoadCall()
    {
        _pipeline?.OnLoad(this);
        OnLoad?.Invoke(); // invoke user-defined load actions ONLY after pipeline is loaded
        TaskManager.WaitAll();
        _loaded = true;
        Igdrasil.Logger.Info("Window loaded!");
    }
    private void OnRenderCall(double delta)
    {
        TaskManager.RenderUpdate();
        if (_pipeline != null) OnRender?.Invoke(_pipeline.Context, (float)delta);
        TaskManager.RenderUpdate();
        Window.SwapBuffers();
    }

    public void Close()
    {
        _pipeline?.Cleanup();
        Window.Close();
        _loaded = false; 
        Igdrasil.Logger.Info("Window closed!");
    }
    public event Action? OnLoad;
    public event Action<IRenderContext, float>? OnRender;
}