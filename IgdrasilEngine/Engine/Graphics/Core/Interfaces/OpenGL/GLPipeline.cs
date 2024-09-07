using IgdrasilEngine.Engine.Graphics.Components;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Game.Components;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Graphics.Core.Interfaces.OpenGL;

public class GLPipeline : IGraphicsPipeline
{
    private GL _gl;
    private GLRenderContext _context;
    private readonly List<IGraphicsLoadingTask> _loaders;

    public GLPipeline(List<IGraphicsLoadingTask> loaders)
    {
        _loaders = loaders;
    }

    public IRenderContext Context => _context;

    public void OnInit(ref WindowOptions options)
    {
        options.API = GraphicsAPI.Default;
    }
    public void OnLoad(GameWindow window)
    {
        _gl = GL.GetApi(window.Window);
        _context = new GLRenderContext(_gl);
        foreach (var loader in _loaders) 
            loader.Load();
        _gl.Enable(EnableCap.DepthTest);
        _gl.Enable(EnableCap.Blend);
        _gl.ClearColor(
            window.ClearColor.X,
            window.ClearColor.Y,
            window.ClearColor.Z,
            window.ClearColor.W
        );
    }

    public void OnRender(float delta)
    {
        var scene = SceneManager.Current;
        if (scene is null) return;
        foreach (var camera in scene.Cameras)
        {
            var state = camera.GetFirstComponent<CameraState>();
            if (state == null) return;
        
            var transform = camera.GetFirstComponent<Transform>();
            if (transform == null) return;
        
            if (SceneManager.Current == null) return;
            var viewport = state.Viewport;
            if (viewport == null) return;
            viewport.Transform = transform;
            viewport.Start();
            scene.Render(viewport, delta);
        }
    }

    public void Cleanup()
    {
        foreach (var loader in _loaders) 
            loader.Unload();
        _gl.Dispose();
    }
}