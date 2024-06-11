using IgdrasilEngine.Engine.Events;
using IgdrasilEngine.Engine.Graphics.StateProcessors;
using IgdrasilEngine.Engine.SceneManagement;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

namespace IgdrasilEngine.Engine.Graphics;

public class Window : GameWindow
{
    public RenderContext RenderContext { get; }
    public Window(NativeWindowSettings settings) : base(GameWindowSettings.Default, settings)
    {
        if ((settings.Flags & ContextFlags.Debug) != ContextFlags.Debug) CLI.Hide();
        
        GL.Enable(EnableCap.DepthTest);
        GL.Enable(EnableCap.Blend);
        RenderContext = new RenderContext();
        OnFramebufferResize(new FramebufferResizeEventArgs(ClientSize));
        
        Input.Initialize(this);
    }

    public void Start()
    {
        Run();
        Dispose();
    }

    protected override void OnLoad()
    {
        base.OnLoad();
        
        if (Properties.TryGet<string>("StartScene", out var scene))
            SceneManager.Load(scene);
        else SceneManager.Load(Properties.Get<int>("StartSceneID"));
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);
        
        if (SceneManager.Current != null)
            SceneManager.Current.Update();
            
        RenderContext.Display();
        SwapBuffers();
        Input.AfterUpdate();
    }

    protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
    { 
        base.OnFramebufferResize(e);
        
        GL.Viewport(0, 0, e.Width, e.Height);
        if (e.Width == 0 || e.Height == 0) return;
        RenderContext.Viewport = new Vector2i(e.Width, e.Height);
        var aspect = (float) e.Height / e.Width;
        RenderContext.View = new Box3(
            -1, -aspect, -1000, 
            1, aspect, 1000
        );
    }
}