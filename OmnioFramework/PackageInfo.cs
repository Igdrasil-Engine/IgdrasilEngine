namespace OmnioFramework;

public class PackageInfo
{
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public string Version { get; private set; } = "1.0.0";
    public string? Author { get; private set; }

    public string GameVersion { get; private set; }
    public string? AssetEntrypoint { get; private set; }
    public string? AssetEncoding { get; private set; }
    public int? Checksum { get; private set; }

    public PackageInfo() { }

    public PackageInfo(string name, string description, string version, string author, 
        string gameVersion, string? assetEntrypoint = null, string? assetEncoding = null)
    {
        Name = name;
        Description = description;
        Version = version;
        Author = author;
        GameVersion = gameVersion;
        AssetEntrypoint = assetEntrypoint;
        AssetEncoding = assetEncoding;
    }
}