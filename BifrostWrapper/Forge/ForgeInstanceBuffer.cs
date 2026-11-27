namespace IgdrasilEngine.Engine.Bifrost.Forge;
/// <summary>Immutable GPU-resident instance data retained by queued Forge frames.</summary>
public sealed class ForgeInstanceBuffer : ForgeObject { internal ForgeInstanceBuffer(ulong handle, ForgeContext context) : base(handle, context) { } }
