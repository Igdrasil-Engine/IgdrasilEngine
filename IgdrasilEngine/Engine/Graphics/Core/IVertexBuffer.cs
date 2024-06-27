using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core;

public interface IVertexBuffer<T> : IDisposable
{
    public void Bind();
    public void Unbind();
    public void Load(T[] data, BufferUsageARB hint);
    public void Update(uint shift, T[] data);
    public void Update(T[] data);
    public void ResetIndex();
}