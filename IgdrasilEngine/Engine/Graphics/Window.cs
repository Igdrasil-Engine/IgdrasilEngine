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
    
    public IWindow Window { get; }
    public Vector4 ClearColor = Vector4.Zero;
    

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
                    _pipeline = new VulkanPipeline();
                    break;
                case RenderEngine.Default:
                case RenderEngine.OpenGL:
                    _pipeline = new GLPipeline();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            if (_loaded) OnLoad();
        }
    }


    public GameWindow(WindowOptions options, RenderEngine engine)
    {
        Window = Create(options);
        Engine = engine;
        Window.Load += OnLoad;
        Window.Render += OnRender;
        Window.Closing += () =>
        {
            _pipeline?.Cleanup();
            Window.Dispose();
        };
    }
    
    
    
    public void Run()
    {
        Window.Run();
    }

    private void OnLoad()
    {
        _pipeline?.OnLoad(this);
        _loaded = true;
    }
    private void OnRender(double delta)
    {
        _pipeline?.OnRender(delta);
        Window.SwapBuffers();
    }
}