using IgdrasilEngine.Engine.Render.Components;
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
        Igdrasil.Logger.Info("Render Engine: OpenGL");
        _gl = GL.GetApi(window.Window);
        _context = new GLRenderContext(_gl);
        foreach (var loader in _loaders) 
            loader.Load();
        _gl.Enable(EnableCap.DepthTest);
        _gl.Enable(EnableCap.Blend);
    }

   

    public void Cleanup()
    {
        foreach (var loader in _loaders) 
            loader.Unload();
        _gl.Dispose();
    }
}