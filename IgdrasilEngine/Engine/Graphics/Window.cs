using IgdrasilEngine.Engine.Runtime;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Game.Components;
using Veldrid;
using Veldrid.Sdl2;
using Veldrid.StartupUtilities;
#pragma warning disable CS8618

namespace IgdrasilEngine.Engine.Graphics;


public class GameWindow
{
    private CommandList _commandList;
    
    public Sdl2Window Window { get; }
    public GraphicsDevice Device { get; private set; }
    public ResourceFactory Factory { get; private set;  }

    public event Action Update;
    public event Action EngineChanged;

    public GameWindow(WindowCreateInfo info, GraphicsBackend engine, GraphicsDeviceOptions options)
    {
        Window = VeldridStartup.CreateWindow(info);
        SetEngine(engine, options);
    }
    private void SetEngine(GraphicsBackend engine, GraphicsDeviceOptions options)
    {
        Device = VeldridStartup.CreateGraphicsDevice(Window, options, engine);
        Factory = Device.ResourceFactory;
        _commandList = Factory.CreateCommandList();
        EngineChanged.Invoke();
    }
    
    public void Run()
    {
        while (Window.Exists)
        {
            Window.PumpEvents();
            Update();
            Render();
        }
        
        SceneManager.Current?.Camera?.Context?.Dispose();
        _commandList.Dispose();
        Device.Dispose();
    }

    private void Render()
    {
        if (SceneManager.Current?.Camera?.Context == null) return;
        SceneManager.Current.Camera.Context.Framebuffer = Device.SwapchainFramebuffer;
        
        _commandList.Begin();
        SceneManager.Current.Render(_commandList);
        _commandList.End();
        
        Device.SubmitCommands(_commandList);
        Device.SwapBuffers();
    }
}