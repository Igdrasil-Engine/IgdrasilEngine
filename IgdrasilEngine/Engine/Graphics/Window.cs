using IgdrasilEngine.Engine.Runtime;
using Veldrid;
using Veldrid.Sdl2;
using Veldrid.StartupUtilities;
#pragma warning disable CS8618

namespace IgdrasilEngine.Engine.Graphics;


public class GameWindow
{
    private RenderContext? _context;
    private CommandList _commandList;
    
    public Sdl2Window Window { get; }
    public GraphicsDevice Device { get; private set; }
    public ResourceFactory Factory { get; private set;  }

    public RenderContext? Context
    {
        get => _context;
        set
        {
            _context = value;
            _context?.Create();
        }
    }

    public event Action Update;

    public GameWindow(WindowCreateInfo info, GraphicsBackend engine, GraphicsDeviceOptions options)
    {
        Window = VeldridStartup.CreateWindow(info);
        SetEngine(engine, options);
    }
    private void SetEngine(GraphicsBackend engine, GraphicsDeviceOptions options)
    {
        _context?.Dispose();
        Device = VeldridStartup.CreateGraphicsDevice(Window, options, engine);
        Factory = Device.ResourceFactory;
        _commandList = Factory.CreateCommandList();
        _context?.Create();
    }
    
    public void Run()
    {
        while (Window.Exists)
        {
            Window.PumpEvents();
            Update();
            Render();
        }
        
        _context?.Dispose();
        _commandList.Dispose();
        Device.Dispose();
    }

    private void Render()
    {
        _commandList.Begin();
        _context?.Render(_commandList);
        _commandList.End();
        
        Device.SubmitCommands(_commandList);
        Device.SwapBuffers();
    }
}