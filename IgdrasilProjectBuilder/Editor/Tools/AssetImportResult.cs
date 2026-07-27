namespace IgdrasilEngine.Editor.Tools;

public sealed class AssetImportResult
{
    public AssetImportResult(object? asset, string name)
    {
        Asset = asset;
        Name = name;
    }

    public object? Asset { get; }
    public string Name { get; }
}
