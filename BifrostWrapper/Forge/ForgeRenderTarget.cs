using IgdrasilEngine.Engine.Bifrost.Forge.Interop;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Offscreen attachments. Queued GPU passes retain their data independently of this handle.</summary>
public sealed class ForgeRenderTarget : ForgeObject
{
    internal ForgeRenderTarget(ulong handle, ForgeContext context, ForgeRenderTargetOptions options) : base(handle, context) => Options = options;
    /// <summary>Immutable attachment dimensions and formats.</summary>
    public ForgeRenderTargetOptions Options { get; }
    /// <summary>Returns an independently disposable texture handle for sampling color in later passes.</summary>
    /// <returns>A color texture; throws when the target is depth-only.</returns>
    public ForgeTexture GetColorTexture() => GetTexture(false);
    /// <summary>Returns an independently disposable depth-only sampling view, including for combined depth/stencil formats.</summary>
    /// <returns>A depth texture; throws when no depth attachment exists.</returns>
    public ForgeTexture GetDepthTexture() => GetTexture(true);
    /// <summary>Synchronously reads stored RGBA8 color pixels after presentation. This waits for GPU work.</summary>
    /// <returns>Tightly packed RGBA8 pixels; sRGB targets return their encoded bytes.</returns>
    public unsafe byte[] ReadColorRgba8()
    {
        CheckUsable();
        var pixels = new byte[checked((int)(checked((ulong)Options.Width * Options.Height * 4)))];
        fixed (byte* data = pixels) ForgeNative.Check(ForgeNative.ReadRenderTargetRgba8(Handle, data, (ulong)pixels.Length));
        return pixels;
    }
    private ForgeTexture GetTexture(bool depth)
    {
        CheckUsable(); ForgeNative.Check(ForgeNative.RenderTargetTexture(Handle, depth ? 1u : 0u, out var result));
        return new ForgeTexture(result, Context!);
    }
}
