namespace IgdrasilEngine.Editor.Build.Graph;

public abstract class BuildNode
{
    protected BuildNode(string id, params string[] dependencies)
    {
        Id = id;
        Dependencies = dependencies;
    }

    public string Id { get; }

    public IReadOnlyList<string> Dependencies { get; }

    public virtual string DisplayName => Id;

    public abstract Task ExecuteAsync(
        BuildContext context,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default);
}
