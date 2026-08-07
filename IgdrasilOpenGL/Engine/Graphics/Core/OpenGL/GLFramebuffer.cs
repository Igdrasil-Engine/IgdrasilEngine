using System.Drawing;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core.OpenGL;

/// <summary>
/// OpenGL реализация фреймбуфера
/// </summary>
internal class GLFramebuffer : IFramebuffer
{
    /// <summary>
    /// OpenGL контекст
    /// </summary>
    private readonly GL _gl;
    /// <summary>
    /// Текстура, связанная с фреймбуфером (если есть)
    /// </summary>
    private readonly GLTexture? _texture;
    /// <summary>
    /// Функция для получения текущего размера вьюпорта
    /// </summary>
    private readonly Func<IVector2> _viewportSize;
    /// <summary>
    /// Идентификатор фреймбуфера в OpenGL
    /// </summary>
    private readonly uint _id;

    /// <summary>
    /// Создает новый фреймбуфер OpenGL
    /// </summary>
    /// <param name="gl">OpenGL контекст</param>
    /// <param name="texture">Текстура, связанная с фреймбуфером (если есть)</param>
    /// <param name="viewportSize">Функция для получения текущего размера вьюпорта</param>
    /// <param name="id">Идентификатор фреймбуфера в OpenGL</param>
    internal GLFramebuffer(GL gl, GLTexture? texture, Func<IVector2> viewportSize, uint id)
    {
        _gl = gl;
        _texture = texture;
        _viewportSize = viewportSize;
        _id = id;
    }

    /// <summary>
    /// Текстура, связанная с фреймбуфером (если есть)
    /// </summary>
    public ITexture? Texture => _texture;

    /// <summary>
    /// Привязывает фреймбуфер для рендеринга
    /// </summary>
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

    /// <summary>
    /// Освобождает ресурсы фреймбуфера
    /// </summary>
    public void Dispose() => _gl.DeleteFramebuffer(_id);
    /// <summary>
    /// Идентификатор фреймбуфера в OpenGL
    /// </summary>
    uint IPointable<uint>.Pointer => _id;
}