using IgdrasilEngine.Engine.Bifrost.Forge.Interop;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>A native texture, image view and sampler. Materials retain assigned texture data.</summary>
public sealed class ForgeTexture : ForgeObject
{
    internal ForgeTexture(ulong handle, ForgeContext context) : base(handle, context) { }

    /// <summary>Replaces this texture's tightly packed RGBA8 pixels without changing its dimensions or color-space.</summary>
    public unsafe void Update(uint width, uint height, ReadOnlySpan<byte> rgba, bool srgb = true)
    {
        CheckUsable();
        fixed (byte* pixels = rgba)
            ForgeNative.Check(ForgeNative.UpdateTexture(Handle, width, height, srgb ? 1 : 0, pixels, (ulong)rgba.Length));
    }
}
