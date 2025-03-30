using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core;

public interface IVertexBuffer<T> : IDisposable, IPointable<uint>
{
    public uint Index { get; set; }
    public void Bind();
    public void Unbind();
    public void Load(ReadOnlySpan<T> data, BufferUsageARB hint);
    public void Update(uint shift, ReadOnlySpan<T> data);
    public void Update(ReadOnlySpan<T> data);
    public void ResetIndex();
}