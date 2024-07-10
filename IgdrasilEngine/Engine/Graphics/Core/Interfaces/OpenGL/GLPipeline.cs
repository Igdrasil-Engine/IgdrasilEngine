using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core.Interfaces.OpenGL;

public class GLPipeline : IGraphicsPipeline
{
    private GL _gl;
    private IRenderContext _context;
    private readonly List<IGraphicsLoadingTask> _loaders;

    public GLPipeline(List<IGraphicsLoadingTask> loaders)
    {
        _loaders = loaders;
    }

    public void OnLoad(GameWindow window)
    {
        _gl = GL.GetApi(window.Window);
        _context = new GLRenderContext(_gl);
        foreach (var loader in _loaders) 
            loader.Load(_context);
        _gl.ClearColor(
            window.ClearColor.X,
            window.ClearColor.Y,
            window.ClearColor.Z,
            window.ClearColor.W
        );
    }

    public void OnRender(float delta)
    {
        _gl.Clear(ClearBufferMask.ColorBufferBit);
        // var scene = SceneManager.Current;
        // if (scene?.Camera?.Viewport == null) return;
        //
        // scene.Render(_context, scene.Camera.Viewport, delta);
    }

    public void Cleanup()
    {
        foreach (var loader in _loaders) 
            loader.Unload(_context);
        _gl.Dispose();
    }
}