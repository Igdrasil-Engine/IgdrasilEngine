namespace IgdrasilEngine.Editor.Build;

public sealed class AssetPackRequest
{
    public required string AssetDirectory { get; init; }
    public required string OutputDirectory { get; init; }
    public required string RootBundleName { get; init; }
    public IReadOnlyList<AssetPackingRuleManifest> PackingRules { get; init; } = [];
    /// <summary>Optional Vulkan compiler used to replace shader source assets with compiled SPIR-V definitions.</summary>
    public IgdrasilEngine.Engine.Bifrost.Shaders.Compilation.IShaderCompilerLibrary? VulkanShaderCompiler { get; init; }
}
