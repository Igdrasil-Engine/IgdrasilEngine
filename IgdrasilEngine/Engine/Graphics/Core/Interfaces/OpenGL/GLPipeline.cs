using System.Drawing;
using IgdrasilEngine.Engine.Physics.Components;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.SceneManagement;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Graphics.Core.Interfaces.OpenGL;

public class GLPipeline : IGraphicsPipeline
{
    private GL _gl;
    private GLRenderContext _context;
    private readonly List<GraphicsLoadingTask> _loaders;

    internal GLPipeline(List<GraphicsLoadingTask> loaders)
    {
        _loaders = loaders;
    }

    public IRenderContext Context => _context;

    public void OnInit(ref Silk.NET.Windowing.WindowOptions options)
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
            var state = camera.GetComponent<CameraState>();
            if (state == null) return;
        
            var transform = camera.GetComponent<Transform>();
            if (transform == null) return;
        
            var viewport = state.Viewport;
            if (viewport == null) return;
            state.Texture?.Bind();
            _gl.Viewport(new Size(viewport.ViewRect.X, viewport.ViewRect.Y));
            viewport.Transform = transform;
            viewport.StartRender();
            scene.Render(viewport, delta);
            state.Texture?.Unbind();
        }
    }

    public void Cleanup()
    {
        foreach (var loader in _loaders) 
            loader.Unload();
        _gl.Dispose();
    }
}