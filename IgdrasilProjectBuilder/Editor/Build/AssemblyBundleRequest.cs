namespace IgdrasilEngine.Editor.Build;

public sealed class AssemblyBundleRequest
{
    public required string InputDirectory { get; init; }
    public required string OutputFilePath { get; init; }
    public bool Encrypt { get; init; } = true;
    public string? Secret { get; init; }
    public string[] ExcludedAssemblyNames { get; init; } = ["IgdrasilCore"];
}
