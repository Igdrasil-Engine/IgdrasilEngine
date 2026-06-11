using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;

namespace IgdrasilEngine.Testing.Visual.Mocks;

public sealed class MockFramebuffer : IFramebuffer
{
    public MockFramebuffer(ITexture? texture)
        : this(0, texture)
    {
    }

    public MockFramebuffer(uint pointer, ITexture? texture)
    {
        Pointer = pointer;
        Texture = texture;
    }

    public uint Pointer { get; }

    public ITexture? Texture { get; }

    public int BindCount { get; private set; }

    public bool IsDisposed { get; private set; }

    public void Bind()
    {
        BindCount++;
    }

    public void Dispose()
    {
        IsDisposed = true;
    }
}
