namespace IgdrasilEngine.Editor.Build;

public sealed class LauncherBuildRequest
{
    public required string ProjectDirectory { get; init; }
    public required string ProjectFilePath { get; init; }
    public required string OutputDirectory { get; init; }
    public required string BootloaderName { get; init; }
    public required string EntryAssemblyName { get; init; }
    public required string BundleFileName { get; init; }
    public string? BootstrapDllPath { get; init; }
    public string? BootstrapDepsJsonPath { get; init; }
    public string? BootstrapRuntimeConfigPath { get; init; }
    public IReadOnlyList<string>? BootstrapSupportFilePaths { get; init; }
    public bool UseHostFxrBootloader { get; init; }
    public string Configuration { get; init; } = "Release";
    /// <summary>Target runtime identifier, or null for the host.</summary>
    public string? RuntimeIdentifier { get; init; }
    /// <summary>Optional WSL distribution used to compile Linux launchers from Windows.</summary>
    public string? WslDistribution { get; init; }
    /// <summary>Launches the self-contained bootstrap from the distribution's runtime directory.</summary>
    public bool SelfContained { get; init; }
}
