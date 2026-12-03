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
    /// <summary>Returns an independently disposable single-sample color texture at the output location index.</summary>
    /// <param name="index">Zero-based color attachment index.</param>
    /// <returns>The stored color or its automatic MSAA resolve.</returns>
    public ForgeTexture GetColorTexture(uint index)
    {
        CheckUsable(); ForgeNative.Check(ForgeNative.RenderTargetColorTexture(Handle,index,out var result));
        return new ForgeTexture(result, Context!);
    }
    /// <summary>Returns an independently disposable depth-only sampling view, including for combined depth/stencil formats.</summary>
    /// <returns>A depth texture; throws when no depth attachment exists.</returns>
    public ForgeTexture GetDepthTexture() => GetTexture(true);
    /// <summary>Synchronously reads stored RGBA8 color pixels after presentation. This waits for GPU work.</summary>
    /// <returns>Tightly packed RGBA8 pixels; sRGB targets return their encoded bytes.</returns>
    public unsafe byte[] ReadColorRgba8()
        => ReadColorRgba8(0);
    /// <summary>Waits for GPU work and reads one stored RGBA8 color attachment, resolving MSAA automatically.</summary>
    /// <param name="index">Zero-based color attachment index.</param>
    /// <returns>Tightly packed RGBA8 pixels.</returns>
    public unsafe byte[] ReadColorRgba8(uint index)
    {
        CheckUsable();
        var pixels = new byte[checked((int)(checked((ulong)Options.Width * Options.Height * 4)))];
        fixed (byte* data = pixels) ForgeNative.Check(ForgeNative.ReadRenderTargetColorRgba8(Handle,index, data, (ulong)pixels.Length));
        return pixels;
    }
    private ForgeTexture GetTexture(bool depth)
    {
        CheckUsable(); ForgeNative.Check(ForgeNative.RenderTargetTexture(Handle, depth ? 1u : 0u, out var result));
        return new ForgeTexture(result, Context!);
    }
    /// <summary>Reads exact unsigned integer texels after GPU completion. Channels are interleaved per pixel.</summary>
    /// <param name="index">Unsigned color attachment index.</param>
    /// <returns>Width × Height × channel count uint values, without conversion to floats.</returns>
    public unsafe uint[] ReadColorUint32(uint index = 0)
    {
        CheckUsable();
        var formats = Options.GetColorFormats();
        if (index >= formats.Length) throw new ArgumentOutOfRangeException(nameof(index));
        var channels = formats[index] switch { ForgeRenderTargetColorFormat.R32Uint => 1, ForgeRenderTargetColorFormat.Rg32Uint => 2, ForgeRenderTargetColorFormat.Rgba32Uint => 4, _ => throw new ArgumentException("ReadColorUint32 requires an unsigned integer attachment.") };
        var data = new uint[checked((int)((ulong)Options.Width * Options.Height * (uint)channels))];
        fixed (uint* pointer = data) ForgeNative.Check(ForgeNative.ReadRenderTargetColorUint32(Handle,index,(byte*)pointer,checked((ulong)data.Length * 4)));
        return data;
    }
}
