namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Compiled compute code for a single storage-image output at binding 0.</summary>
/// <param name="Shader">SPIR-V compute entry point main.</param>
/// <param name="OutputFormat">Format used by RuneOutput.</param>
public sealed record ForgeComputeDescription(ForgeShaderCode Shader, ForgeRenderTargetColorFormat OutputFormat)
{
    /// <summary>Rune property schema used by the compute stage.</summary>
    public IReadOnlyList<IgdrasilEngine.Engine.Bifrost.Primitives.Shaders.ShaderPropertyDefinition> Properties { get; init; } = [];
    /// <summary>Requires an unsigned identity texture at dispatch.</summary>
    public bool RequiresIdTexture { get; init; }
}
