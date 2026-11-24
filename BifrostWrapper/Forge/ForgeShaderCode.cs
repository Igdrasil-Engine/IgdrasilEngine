namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Opaque adapter-specific shader bytes, copied when creating a material.</summary>
public sealed record ForgeShaderCode(string Format, byte[] Code);
