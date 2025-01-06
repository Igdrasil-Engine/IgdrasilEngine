using IgdrasilEngine.Engine.Graphics.Structures;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core.Interfaces.OpenGL;

public class GLFramebuffer : IFramebuffer
{
    private readonly GL _gl;
    private readonly GLTexture? _texture;
    private readonly uint _id;

    internal GLFramebuffer(GL gl, GLTexture? texture, uint id)
    {
        _gl = gl;
        _texture = texture;
        _id = id;
    }


    public ITexture? Texture => _texture;

    public void Bind()
    {
        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, _id);
        if (_texture.HasValue) _gl.FramebufferTexture(
            FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0, _texture.Value.Id ,0);
    }

    public void Dispose() => _gl.DeleteFramebuffer(_id);
}