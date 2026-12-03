using IgdrasilEngine.Engine.Bifrost.Forge.Interop;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>A native texture, image view and sampler. Materials retain assigned texture data.</summary>
public sealed class ForgeTexture : ForgeObject
{
    internal ForgeTexture(ulong handle, ForgeContext context) : base(handle, context) { }

    /// <summary>Color format of this sampled view; None denotes a depth view.</summary>
    public ForgeRenderTargetColorFormat ColorFormat
    { get { CheckUsable(); ForgeNative.Check(ForgeNative.TextureColorFormat(Handle,out var format)); return (ForgeRenderTargetColorFormat)format; } }

    /// <summary>Retains the native image independently of this managed handle, for an imported compute owner.</summary>
    /// <returns>An independently disposable handle for the same texture.</returns>
    public ForgeTexture Retain()
    {
        CheckUsable();
        ForgeNative.Check(ForgeNative.RetainTexture(Handle, out var retained));
        return new ForgeTexture(retained, Context!);
    }

    /// <summary>Exports three owned OS handles (Win32 NT handles or Linux FDs) exactly once, before external publication.</summary>
    /// <returns>Handles that must outlive imported compute objects.</returns>
    public ForgeExternalTextureHandles ExportExternalHandles()
    {
        CheckUsable();
        ForgeNative.Check(ForgeNative.ExportExternalTexture(Handle, out var memory, out var toCompute, out var toGraphics, out var width, out var height));
        return new ForgeExternalTextureHandles(memory, toCompute, toGraphics, width, height);
    }

    /// <summary>Enqueues graphics acquisition after an external writer has released memory and signaled completion.</summary>
    public void PublishExternalWrite()
    {
        CheckUsable();
        ForgeNative.Check(ForgeNative.PublishExternalTexture(Handle));
    }

    /// <summary>Replaces this texture's tightly packed RGBA8 pixels without changing its dimensions or color-space.</summary>
    public unsafe void Update(uint width, uint height, ReadOnlySpan<byte> rgba, bool srgb = true)
    {
        CheckUsable();
        fixed (byte* pixels = rgba)
            ForgeNative.Check(ForgeNative.UpdateTexture(Handle, width, height, srgb ? 1 : 0, pixels, (ulong)rgba.Length));
    }
}
