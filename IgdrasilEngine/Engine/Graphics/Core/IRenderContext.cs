using IgdrasilEngine.Engine.Graphics.Buffers;
using IgdrasilEngine.Engine.Graphics.Structures;
using Silk.NET.OpenGL;
using Buffer = System.Buffer;

namespace IgdrasilEngine.Engine.Graphics.Core;

public interface IRenderContext
{
    public Buffer<IShader> GetShaderBuffer();
    public Buffer<ITexture> GetTextureBuffer();
    
    public IVertexBuffer<T> CreateVertexBuffer<T>(BufferTargetARB target) where T : unmanaged;
    public IVertexAttributes CreateVertexAttributes();
    public ITexture CreateTexture(RawImage image);
    public void SetActiveTexture(TextureUnit unit);
    public void SetBlendFunction(BlendingFactor baseBlend, BlendingFactor drawableBlend);
    public IShader CreateShader(IReadOnlyList<ShaderScript> shaders);
    public void Clear(ClearBufferMask mask);
    public void DrawArrays(PrimitiveType primitiveType, int shift, uint size);
    public void DrawElements(PrimitiveType primitiveType, int shift, uint size, DrawElementsType type);
}