namespace IgdrasilEngine.Editor.Build;

public sealed class ProjectBuildResult
{
    public required string StagingDirectory { get; init; }
    public required string DistributionDirectory { get; init; }
    public required string EntryAssemblyName { get; init; }
    public string? AssemblyBundlePath { get; init; }
    public string? BootloaderPath { get; init; }
    public string? BootstrapPath { get; init; }
    public required IReadOnlyList<string> BundledAssemblies { get; init; }
    public required IReadOnlyList<string> CopiedFiles { get; init; }
}
