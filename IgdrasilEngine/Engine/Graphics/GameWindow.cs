using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Core.Interfaces.OpenGL;
using IgdrasilEngine.Engine.Graphics.Core.Interfaces.Vulkan;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.Windowing;
using static Silk.NET.Windowing.Window;

#pragma warning disable CS8618

namespace IgdrasilEngine.Engine.Graphics;


public class GameWindow
{
    private RenderEngine _engine;
    private IGraphicsPipeline? _pipeline;
    private bool _loaded;

    public IRenderContext? Context => _pipeline?.Context; 
    public IWindow Window { get; }
    public Vector4 ClearColor = Vector4.Zero;
    public List<IGraphicsLoadingTask> Loaders { get; } = new();
    public event Action<double>? Update;
    

    public RenderEngine Engine
    {
        get => _engine;
        set
        {
            _pipeline?.Cleanup();
            _engine = value;
            switch (_engine)
            {
                case RenderEngine.Vulkan:
                    _pipeline = new VulkanPipeline(Loaders);
                    break;
                case RenderEngine.Default:
                case RenderEngine.OpenGL:
                    _pipeline = new GLPipeline(Loaders);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            if (_loaded) OnLoad();
            
        }
    }


    public GameWindow(WindowOptions options, RenderEngine engine)
    {
        Engine = engine;
        OnInit(ref options);
        Window = Create(options);
        Window.Load += OnLoad;
        Window.Render += OnRender;
        Window.Update += Update;
        Window.Closing += () => _pipeline?.Cleanup();
    }
    
    
    
    public void Run()
    {
        Window.IsVisible = true;
        Window.Run();
    }

    private void OnInit(ref WindowOptions options)
    {
        _pipeline?.OnInit(ref options);
    }
    private void OnLoad()
    {
        _pipeline?.OnLoad(this);
        _loaded = true;
    }
    private void OnRender(double delta)
    {
        _pipeline?.OnRender((float)delta);
        Window.SwapBuffers();
    }
}