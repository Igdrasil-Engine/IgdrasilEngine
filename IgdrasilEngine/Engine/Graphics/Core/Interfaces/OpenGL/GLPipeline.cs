using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Graphics.Core.Interfaces.OpenGL;

public class GLPipeline : IGraphicsPipeline
{
    private GL _gl;
    private IRenderContext _context;
    public void OnLoad(IWindow window)
    {
        _gl = GL.GetApi(window);
        _context = new GLRenderContext(_gl);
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