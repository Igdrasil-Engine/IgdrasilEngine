using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Graphics.Core.Interfaces.OpenGL;

public class GLPipeline : IGraphicsPipeline
{
    private GL _gl;
    private IRenderContext _context;

    public void OnLoad(GameWindow window)
    {
        _gl = GL.GetApi(window.Window);
        _context = new GLRenderContext(_gl);
        _gl.ClearColor(
            window.ClearColor.X,
            window.ClearColor.Y,
            window.ClearColor.Z,
            window.ClearColor.W
        );
    }

    public void OnRender(double delta)
    {
        _gl.Clear(ClearBufferMask.ColorBufferBit);
        
    }

    public void Cleanup()
    {
        _gl.Dispose();
    }
}