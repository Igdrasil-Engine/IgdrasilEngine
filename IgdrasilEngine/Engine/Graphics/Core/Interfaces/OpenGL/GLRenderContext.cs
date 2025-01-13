using IgdrasilEngine.Engine.Graphics.Buffers;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core.Interfaces.OpenGL;

public class GLRenderContext : IRenderContext
{
    private readonly GL _gl;
    private readonly Buffer<IShader> _shaderBuffer = new();
    private readonly Buffer<ITexture> _textureBuffer = new();

    public GLRenderContext(GL gl)
    {
        _gl = gl;
    }

    public IShader CreateShader(CompiledShaderProgram shaderProgram)
    {
        return new GLShader(_gl, shaderProgram);
    }

    public void Clear(ClearBufferMask mask)
    {
        _gl.Clear(mask);
    }

    public Buffer<IShader> GetShaderBuffer()
    {
        return _shaderBuffer;
    }

    public Buffer<ITexture> GetTextureBuffer()
    {
        return _textureBuffer;
    }

    public IVertexBuffer<T> CreateVertexBuffer<T>(BufferTargetARB target) where T : unmanaged
    {
        return new GLVertexBuffer<T>(_gl, target);
    }

    public IVertexAttributes CreateVertexAttributes()
    {
        return new GLVertexAttributes(_gl);
    }

    public ITexture CreateTexture(RawImage image)
    {
        return new GLTexture(_gl, image);
    }

    public void SetActiveTexture(TextureUnit unit)
    {
        _gl.ActiveTexture(unit);
    }

    public void SetPolygonMode(TriangleFace face, PolygonMode mode)
    {
        _gl.PolygonMode(face, mode);
    }

    public void SetBlend(BlendingFactor source, BlendingFactor destination)
    {
        _gl.BlendFunc(source, destination);
    }

    public IShader CreateShader(IReadOnlyList<ShaderScript> shaders)
    {
        return new GLShader(_gl, shaders);
    }

    public void DrawArrays(PrimitiveType primitiveType, int shift, uint size)
    {
        _gl.DrawArrays(primitiveType, shift, size);
    }

    public void DrawElements(PrimitiveType primitiveType, int shift, uint size, DrawElementsType type)
    {
        unsafe
        {
            _gl.DrawElements(primitiveType, size, type, (void*)shift);
        }
    }

    public IFramebuffer? CreateFramebuffer(string textureName)
    { 
        if (!_textureBuffer.Contains(textureName)) return null;
        var id = _gl.GenFramebuffer();
        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, id);
        var texture = _textureBuffer[textureName];
        texture.Bind();
        return new GLFramebuffer(_gl, 
            (GLTexture)texture, 
            () => new Vector2I((int) texture.Width, (int) texture.Height),
            id);
    }

    public IFramebuffer CreateFramebuffer(uint id, Func<Vector2I> viewportSize) => 
        new GLFramebuffer(_gl, null, viewportSize, id);
}