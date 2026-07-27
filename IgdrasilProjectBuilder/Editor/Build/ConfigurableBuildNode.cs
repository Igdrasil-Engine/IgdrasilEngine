using IgdrasilEngine.Editor.Build.Graph;

namespace IgdrasilEngine.Editor.Build;

internal sealed class ConfigurableBuildNode : BuildNode
{
    private readonly BuildNode _inner;

    public ConfigurableBuildNode(BuildNode inner, IReadOnlyList<string> dependencies) : base(inner.Id, dependencies.ToArray())
    {
        _inner = inner;
    }

    public override string DisplayName => _inner.DisplayName;

    public override Task ExecuteAsync(
        BuildContext context,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        return _inner.ExecuteAsync(context, progress, cancellationToken);
    }
}
