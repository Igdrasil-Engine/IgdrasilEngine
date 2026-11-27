namespace IgdrasilEngine.Editor.Build;

public sealed class ProjectBuildResult
{
    /// <summary>Results of configured targets; empty for an individual build.</summary>
    public IReadOnlyList<ProjectBuildResult> TargetResults { get; init; } = [];
    /// <summary>Runtime identifier of an individual build, or null for host and aggregate results.</summary>
    public string? RuntimeIdentifier { get; init; }
    public required string StagingDirectory { get; init; }
    public required string DistributionDirectory { get; init; }
    public required string EntryAssemblyName { get; init; }
    public string? AssemblyBundlePath { get; init; }
    public string? BootloaderPath { get; init; }
    public string? BootstrapPath { get; init; }
    public required IReadOnlyList<string> BundledAssemblies { get; init; }
    public required IReadOnlyList<string> CopiedFiles { get; init; }
}
