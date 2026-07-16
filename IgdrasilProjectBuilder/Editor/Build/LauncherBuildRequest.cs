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
}
