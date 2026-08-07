namespace IgdrasilEngine.Editor.Build;

public sealed class AssetPackingRuleManifest
{
    public required string BundleName { get; init; }
    public string? PathStartsWith { get; init; }
    public string? AssetType { get; init; }
    public string? Content { get; init; }
    public string[]? Extensions { get; init; }
    public int Priority { get; init; }
}
