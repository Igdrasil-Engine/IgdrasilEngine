using IgdrasilEngine.Engine.Graphics.Structures;

namespace IgdrasilEngine.Testing.Visual.Mocks;

public sealed class MockTexture : ITexture
{
    public MockTexture(uint width, uint height, uint pointer = 0)
    {
        Width = width;
        Height = height;
        Pointer = pointer;
    }

    public uint Width { get; }

    public uint Height { get; }

    public uint Pointer { get; }

    public int BindCount { get; private set; }

    public int UnbindCount { get; private set; }

    public bool IsDisposed { get; private set; }

    public void Bind()
    {
        BindCount++;
    }

    public void Unbind()
    {
        UnbindCount++;
    }

    public void Dispose()
    {
        IsDisposed = true;
    }
}
