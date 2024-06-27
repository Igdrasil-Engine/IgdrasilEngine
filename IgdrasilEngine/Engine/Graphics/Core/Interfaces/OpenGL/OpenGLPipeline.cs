using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Graphics.Core.Interfaces.OpenGL;

public class OpenGLPipeline : IGraphicsPipeline
{
    private GL _gl;
    public void OnLoad(IWindow window)
    {
        _gl = GL.GetApi(window);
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