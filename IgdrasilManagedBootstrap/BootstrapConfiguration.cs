namespace IgdrasilManagedBootstrap;

internal sealed class BootstrapConfiguration
{
    public string BundleFile { get; init; } = "assemblies.pack";
    public string BundleSecret { get; init; } = string.Empty;
    public bool BundleEncrypted { get; init; } = true;
    public string EntryAssembly { get; init; } = string.Empty;
    public string WindowTitle { get; init; } = string.Empty;
    public int? WindowWidth { get; init; }
    public int? WindowHeight { get; init; }
    public string? GameLoaderType { get; init; }
    public string? EntryType { get; init; }
    public string? EntryMethod { get; init; }
}
