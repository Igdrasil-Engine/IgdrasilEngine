namespace IgdrasilEngine.Editor.Build.Graph;

public sealed class BuildGraph
{
    private readonly Dictionary<string, BuildNode> _nodes = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyDictionary<string, BuildNode> Nodes => _nodes;

    public BuildGraph Add(BuildNode node)
    {
        _nodes[node.Id] = node;
        return this;
    }

    public BuildNode GetNode(string id)
    {
        if (_nodes.TryGetValue(id, out var node))
            return node;

        throw new InvalidOperationException($"Build node '{id}' was not registered.");
    }
}
