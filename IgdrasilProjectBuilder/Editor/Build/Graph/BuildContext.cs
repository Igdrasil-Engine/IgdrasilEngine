namespace IgdrasilEngine.Editor.Build.Graph;

public sealed class BuildContext
{
    private readonly Dictionary<string, BuildArtifact> _artifacts = new(StringComparer.OrdinalIgnoreCase);

    public BuildContext(ProjectBuildRequest request)
    {
        Request = request;
    }

    public ProjectBuildRequest Request { get; }

    public IReadOnlyDictionary<string, BuildArtifact> Artifacts => _artifacts;

    public void SetArtifact(string name, object value)
    {
        _artifacts[name] = new BuildArtifact(name, value);
    }

    public bool TryGetArtifact<T>(string name, out T? value)
    {
        if (_artifacts.TryGetValue(name, out var artifact) && artifact.Value is T typed)
        {
            value = typed;
            return true;
        }

        value = default;
        return false;
    }

    public T GetArtifact<T>(string name)
    {
        if (TryGetArtifact<T>(name, out var value) && value is not null)
            return value;

        throw new InvalidOperationException($"Artifact '{name}' was not found or has an unexpected type.");
    }
}
