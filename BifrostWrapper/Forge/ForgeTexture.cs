namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>A native texture, image view and sampler. Materials retain assigned texture data.</summary>
public sealed class ForgeTexture : ForgeObject
{
    internal ForgeTexture(ulong handle, ForgeContext context) : base(handle, context) { }
}
