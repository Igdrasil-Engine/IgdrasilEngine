using System.Drawing;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core.OpenGL;

internal class GLFramebuffer : IFramebuffer
{
    private readonly GL _gl;
    private readonly GLTexture? _texture;
    private readonly Func<IVector2> _viewportSize;
    private readonly uint _id;

    internal GLFramebuffer(GL gl, GLTexture? texture, Func<IVector2> viewportSize, uint id)
    {
        _gl = gl;
        _texture = texture;
        _viewportSize = viewportSize;
        _id = id;
    }


    public ITexture? Texture => _texture;

    public void Bind()
    {
        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, _id);
        if (_texture.HasValue)
            _gl.FramebufferTexture(
                FramebufferTarget.Framebuffer, 
                FramebufferAttachment.ColorAttachment0, 
                ((IPointable<uint>)_texture.Value).Pointer, 0);
        var viewportSize = _viewportSize.Invoke();
        _gl.Viewport(new Size(viewportSize.X, viewportSize.Y));
    }

    public void Dispose() => _gl.DeleteFramebuffer(_id);
    uint IPointable<uint>.Pointer => _id;
}