using IgdrasilEngine.Engine.Graphics.Structures;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core.OpenGL;

/// <summary>
/// OpenGL 2D texture wrapper managing image data on the GPU.
/// </summary>
/// <remarks>
/// GLTexture is a struct that wraps an OpenGL texture object created from RawImage.
/// Handles texture lifecycle: creation with parameters, binding for rendering, and GPU resource cleanup.
/// 
/// Lifecycle:
/// 1. Constructor loads image data to GPU texture
/// 2. Apply texture parameters (filtering, wrapping)
/// 3. Generate mipmaps for optimized rendering
/// 4. Bind() activates texture for rendering
/// 5. Unbind() deactivates texture
/// 6. Dispose() releases GPU texture resources
/// 
/// Note: GLTexture is a struct, so passing by value copies the handle. Reference and dispose carefully.
/// </remarks>
internal struct GLTexture : ITexture
{
    /// <summary>
    /// Texture width in pixels.
    /// </summary>
    /// <remarks>Read from RawImage during construction.</remarks>
    public uint Width { get; }
    
    /// <summary>
    /// Texture height in pixels.
    /// </summary>
    /// <remarks>Read from RawImage during construction.</remarks>
    public uint Height { get; }
    
    /// <summary>
    /// OpenGL API context for texture operations.
    /// </summary>
    private readonly GL _gl;
    
    /// <summary>
    /// OpenGL texture object identifier.
    /// </summary>
    /// <remarks>Created via glGenTextures() during construction.</remarks>
    private readonly uint _id;

    /// <summary>
    /// Initializes a texture from image data.
    /// </summary>
    /// <param name="gl">OpenGL API context for texture creation and configuration.</param>
    /// <param name="image">RawImage containing pixel data, dimensions, and texture parameters (filtering, wrapping).</param>
    /// <remarks>
    /// Texture creation steps:
    /// 1. Generate texture object (glGenTextures)
    /// 2. Bind to GL_TEXTURE_2D target
    /// 3. Upload pixel data as RGBA format (glTexImage2D)
    /// 4. Apply all parameters from RawImage.Parameters (filtering, wrapping modes)
    /// 5. Generate mipmaps for optimized rendering at different scales
    /// 
    /// After construction, texture is ready for rendering but unbound.
    /// Call Bind() before rendering to activate it in a texture unit.
    /// </remarks>
    internal GLTexture(GL gl, RawImage image)
    {
        _gl = gl;
        _id = gl.GenTexture();
        Width = image.Width;
        Height = image.Height;
        gl.BindTexture(TextureTarget.Texture2D, _id);
        
        gl.TexImage2D<byte>(TextureTarget.Texture2D, 0, 
            InternalFormat.Rgba, image.Width, image.Height, 
            0, PixelFormat.Rgba, PixelType.UnsignedByte, image.Data);
        
        foreach (var parameter in image.Parameters)
            gl.TexParameter(TextureTarget.Texture2D, parameter.Name, parameter.Value);

        gl.GenerateMipmap(TextureTarget.Texture2D);
    }

    /// <summary>
    /// Activates this texture for rendering operations.
    /// </summary>
    /// <remarks>
    /// Calls glBindTexture(GL_TEXTURE_2D, _id). After binding, subsequent fragment shader
    /// texture operations use this texture. Binding persists until another texture is bound
    /// or Unbind() is called.
    /// </remarks>
    public void Bind()
    {
        _gl.BindTexture(TextureTarget.Texture2D, _id);
    }

    /// <summary>
    /// Deactivates this texture for rendering.
    /// </summary>
    /// <remarks>
    /// Calls glBindTexture(GL_TEXTURE_2D, 0). Unbinding ensures texture won't be accidentally
    /// used by subsequent renders. Optional but good practice for state management.
    /// </remarks>
    public void Unbind()
    {
        _gl.BindTexture(TextureTarget.Texture2D, 0);
    }

    /// <summary>
    /// Releases GPU texture resources.
    /// </summary>
    /// <remarks>
    /// Calls glDeleteTexture(). After disposal, this texture cannot be used.
    /// Since GLTexture is a struct, ensure only one copy calls Dispose() or use reference types.
    /// </remarks>
    public void Dispose()
    {
        _gl.DeleteTexture(_id);
    }
    /// <summary>
    /// Gets the underlying OpenGL texture ID.
    /// </summary>
    uint IPointable<uint>.Pointer => _id;
}