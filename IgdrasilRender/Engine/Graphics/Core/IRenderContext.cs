using IgdrasilEngine.Engine.Graphics.Buffers;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core;

public interface IRenderContext
{
    public Buffer<IShader> GetShaderBuffer();
    public Buffer<ITexture> GetTextureBuffer();
    
    public IVertexBuffer<T> CreateVertexBuffer<T>(BufferTargetARB target) where T : unmanaged;
    public IVertexAttributes CreateVertexAttributes();
    public ITexture CreateTexture(RawImage image);
    public void SetActiveTexture(TextureUnit unit);
    public void SetPolygonMode(TriangleFace face, PolygonMode mode);
    public void SetBlend(BlendingFactor source, BlendingFactor destination);
    public IShader CreateShader(IReadOnlyList<ShaderScript> shaders);
    public IShader CreateShader(CompiledShaderProgram shaderProgram);
    public void Clear(ClearBufferMask mask);
    public void ClearColor(Vector4 color);
    public void DrawArrays(PrimitiveType primitiveType, int shift, uint size);
    public void DrawElements(PrimitiveType primitiveType, int shift, uint size, DrawElementsType type);
    public IFramebuffer CreateFramebuffer(string textureName);
    internal IFramebuffer CreateFramebuffer(uint id, Func<Vector2I> viewportSize);
}