namespace IgdrasilEngine.Editor.Build;

public sealed class AssetPackRequest
{
    public required string AssetDirectory { get; init; }
    public required string OutputDirectory { get; init; }
    public required string RootBundleName { get; init; }
    public IReadOnlyList<AssetPackingRuleManifest> PackingRules { get; init; } = [];
}
