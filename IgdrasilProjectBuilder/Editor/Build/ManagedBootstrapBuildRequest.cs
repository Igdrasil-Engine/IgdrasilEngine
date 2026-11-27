namespace IgdrasilEngine.Editor.Build;

public sealed class ManagedBootstrapBuildRequest
{
    public required string OutputDirectory { get; init; }
    public required string BootstrapProjectPath { get; init; }
    public required string BootstrapAssemblyName { get; init; }
    public required string GameAssemblyName { get; init; }
    public required string BundleFileName { get; init; }
    public required string BundleSecret { get; init; }
    public required string WindowTitle { get; init; }
    public int? WindowWidth { get; init; }
    public int? WindowHeight { get; init; }
    public bool BundleEncrypted { get; init; } = true;
    public string Configuration { get; init; } = "Release";
    /// <summary>Target runtime identifier, or null for the host.</summary>
    public string? RuntimeIdentifier { get; init; }
    /// <summary>Publishes an apphost with its private .NET runtime instead of requiring an installed runtime.</summary>
    public bool SelfContained { get; init; }
}
