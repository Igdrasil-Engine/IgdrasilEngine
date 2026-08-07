namespace IgdrasilEngine.Editor.Build;

public sealed class AssemblyBundleResult
{
    public required string OutputFilePath { get; init; }
    public required IReadOnlyList<string> BundledAssemblies { get; init; }
}
