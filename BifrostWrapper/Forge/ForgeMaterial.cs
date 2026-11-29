using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Bifrost.Forge.Interop;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>A native material instance. Draw captures a snapshot of its texture and tint.</summary>
public sealed class ForgeMaterial : ForgeObject
{
    internal ForgeMaterial(ulong handle, ForgeContext context) : base(handle, context) { }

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
