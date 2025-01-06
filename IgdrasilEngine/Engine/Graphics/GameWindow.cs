using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Core.Interfaces.OpenGL;
using IgdrasilEngine.Engine.Graphics.Core.Interfaces.Vulkan;
using IgdrasilEngine.Engine.Input;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Runtime.Task;
using Silk.NET.Windowing;
using static Silk.NET.Windowing.Window;

namespace IgdrasilEngine.Engine.Graphics;


public class GameWindow
{
    private RenderEngine _engine;
    private IGraphicsPipeline? _pipeline;
    private bool _loaded;

    public IRenderContext? Context => _pipeline?.Context; 
    public IWindow Window { get; }
    public Vector4 ClearColor = Vector4.Zero;
    public List<GraphicsLoadingTask> Loaders { get; } = new();
    public event Action<double>? Update;
    public event Action? Closing;
    

    public RenderEngine Engine
    {
        get => _engine;
        set
        {
            _pipeline?.Cleanup();
            _engine = value;
            _pipeline = _engine switch
            {
                RenderEngine.Vulkan => new VulkanPipeline(Loaders),
                RenderEngine.OpenGL => new GLPipeline(Loaders),
                _ => throw new ArgumentOutOfRangeException()
            };
            if (_loaded) OnLoad();
            
        }
    }

    public GameWindow(WindowOptions options)
    {
        Engine = options.Engine;
        var silkOptions = options.SilkOptions;
        OnInit(ref silkOptions);
        Window = Create(silkOptions);
        Window.Load += OnLoad;
        Window.Render += OnRender;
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

    private void OnInit(ref Silk.NET.Windowing.WindowOptions options)
    {
        _pipeline?.OnInit(ref options);
    }
    private void OnLoad()
    {
        InputSystem.Initialize(this);
        _pipeline?.OnLoad(this);
        TaskManager.WaitAll();
        _loaded = true;
    }
    private void OnRender(double delta)
    {
        // TODO: Somewhere in pipeline bug that renders only one half of frames, another half are black
        TaskManager.RenderUpdate();
        _pipeline?.OnRender((float)delta);
        Window.SwapBuffers();
    }

    public void Close()
    {
        _pipeline?.Cleanup();
        Window.Close();
        _loaded = false; 
    }
}