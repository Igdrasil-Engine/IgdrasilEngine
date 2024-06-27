using IgdrasilEngine.Engine.Graphics.Structures;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core;

public interface IRenderContext
{
    public IVertexBuffer<T> CreateVertexBuffer<T>(BufferTargetARB target) where T : unmanaged;
    public IVertexAttributes CreateVertexAttributes();
    public ITexture CreateTexture(RawImage image);

    public void DrawArrays(PrimitiveType primitiveType, int shift, uint size);
    public void DrawElements(PrimitiveType primitiveType, int shift, uint size, DrawElementsType type);
}