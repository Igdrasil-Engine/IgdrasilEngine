namespace IgdrasilEngine.Editor.Build;

public sealed class ProjectBuildNodeManifest
{
    public required string Id { get; init; }
    public bool Enabled { get; init; } = true;
    public string[]? DependsOn { get; init; }
}
