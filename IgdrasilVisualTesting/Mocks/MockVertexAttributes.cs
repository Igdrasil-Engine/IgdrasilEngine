using IgdrasilEngine.Engine.Graphics.Core;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Testing.Visual.Mocks;

public sealed class MockVertexAttributes : IVertexAttributes
{
    private readonly HashSet<uint> _enabledAttributes = [];

    public uint Pointer { get; init; }

    public List<(uint Index, int Size, VertexAttribPointerType Type, bool Normalized, uint Stride, int Offset)> Attributes { get; } = [];

    public int BindCount { get; private set; }

    public int UnbindCount { get; private set; }

    public bool IsDisposed { get; private set; }

    public void AddAttribute(
        uint index,
        int size,
        VertexAttribPointerType type,
        bool normalized,
        uint stride,
        int offset)
    {
        Attributes.Add((index, size, type, normalized, stride, offset));
    }

    public void Bind()
    {
        BindCount++;
    }

    public void Unbind()
    {
        UnbindCount++;
    }

    public bool EnableAttribute(uint index)
    {
        return _enabledAttributes.Add(index);
    }

    public bool DisableAttribute(uint index)
    {
        return _enabledAttributes.Remove(index);
    }

    public void Dispose()
    {
        IsDisposed = true;
    }
}
