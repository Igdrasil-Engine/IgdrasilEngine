using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core;

public interface IVertexAttributes : IDisposable, IPointable<uint>
{
    public void AddAttribute(uint index, int size,
        VertexAttribPointerType type,
        bool normalized, uint stride, int offset);

    public void Bind();
    public void Unbind();
    public bool EnableAttribute(uint index);
    public bool DisableAttribute(uint index);
}