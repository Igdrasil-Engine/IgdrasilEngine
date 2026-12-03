using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Bifrost.Forge.Interop;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>A native material instance. Draw snapshots its parameters, textures and tint.</summary>
public sealed class ForgeMaterial : ForgeParameterizedObject
{
    /// <summary>Nonzero identity of this material instance, never reused in its context.</summary>
    public uint MaterialId { get; }
    private readonly bool _requiresIds;
    private bool _hasIds;
    internal ForgeMaterial(ulong handle, ForgeContext context, ForgeParameterLayout layout, bool requiresIds) : base(handle, context, layout, false)
    { MaterialId = context.AllocateMaterialId(this); _requiresIds = requiresIds; }
    internal void PrepareDraw(ForgeFrame frame)
    {
        if (_requiresIds && !_hasIds) throw new InvalidOperationException("This pass requires SetIdTexture before drawing.");
        FlushParameters();
        ForgeNative.Check(ForgeNative.SetDrawIdentity(frame.Handle,frame.ObjectId,MaterialId));
    }
    /// <summary>Assigns an unsigned RG/RGBA identity texture for RuneLoadIds. Queued draws retain their current input.</summary>
    public void SetIdTexture(ForgeTexture texture)
    {
        CheckUsable(); ArgumentNullException.ThrowIfNull(texture); CheckCompatible(texture);
        if (texture.ColorFormat is not (ForgeRenderTargetColorFormat.Rg32Uint or ForgeRenderTargetColorFormat.Rgba32Uint))
            throw new ArgumentException("ID input requires Rg32Uint or Rgba32Uint.",nameof(texture));
        ForgeNative.Check(ForgeNative.SetIdTexture(Handle,texture.Handle)); _hasIds = true;
    }

    /// <summary>Assigns a base-color texture; previously queued draws retain their existing texture snapshot.</summary>
    public void SetTexture(ForgeTexture texture)
    {
        CheckUsable(); ArgumentNullException.ThrowIfNull(texture); CheckCompatible(texture);
        ForgeNative.Check(ForgeNative.SetTexture(Handle, texture.Handle));
    }

    /// <summary>Assigns depth sampling at set 0, binding 2. Queued draws retain their current binding.</summary>
    /// <param name="texture">Depth view obtained from a render target in this context.</param>
    public void SetDepthTexture(ForgeTexture texture)
    {
        CheckUsable(); ArgumentNullException.ThrowIfNull(texture); CheckCompatible(texture); texture.CheckUsable();
        ForgeNative.Check(ForgeNative.SetDepthTexture(Handle, texture.Handle));
    }

    /// <summary>Sets the RGBA tint for subsequent Draw calls.</summary>
    public void SetBaseColor(FVector4 color) { CheckUsable(); ForgeNative.Check(ForgeNative.SetBaseColor(Handle, in color)); }
}
