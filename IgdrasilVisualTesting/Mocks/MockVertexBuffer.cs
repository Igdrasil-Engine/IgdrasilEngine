using IgdrasilEngine.Engine.Graphics.Core;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Testing.Visual.Mocks;

public sealed class MockVertexBuffer<T> : IVertexBuffer<T> where T : unmanaged
{
    public uint Index { get; set; }

    public uint Pointer { get; init; }

    public int BindCount { get; private set; }

    public int UnbindCount { get; private set; }

    public int LoadCount { get; private set; }

    public int UpdateCount { get; private set; }

    private T[] _data = [];

    public IReadOnlyList<T> Data => _data;

    public bool IsDisposed { get; private set; }

    public void Bind()
    {
        BindCount++;
    }

    public void Unbind()
    {
        UnbindCount++;
    }

    public void Load(ReadOnlySpan<T> data, BufferUsageARB hint)
    {
        LoadCount++;
        _data = data.ToArray();
    }

    public void Update(uint shift, ReadOnlySpan<T> data)
    {
        UpdateCount++;

        if (shift == 0)
        {
            _data = data.ToArray();
            return;
        }

        var required = (int)shift + data.Length;
        if (_data.Length < required)
            Array.Resize(ref _data, required);

        data.CopyTo(_data.AsSpan((int)shift));
    }

    public void Update(ReadOnlySpan<T> data)
    {
        Update(0, data);
    }

    public void ResetIndex()
    {
        Index = 0;
    }

    public void Dispose()
    {
        IsDisposed = true;
    }
}
