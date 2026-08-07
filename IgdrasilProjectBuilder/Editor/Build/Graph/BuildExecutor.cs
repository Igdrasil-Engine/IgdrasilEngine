namespace IgdrasilEngine.Editor.Build.Graph;

public sealed class BuildExecutor
{
    public async Task ExecuteAsync(
        BuildGraph graph,
        BuildContext context,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        foreach (var node in TopologicalSort(graph))
        {
            cancellationToken.ThrowIfCancellationRequested();
            progress?.Report($"Running node '{node.DisplayName}'...");
            await node.ExecuteAsync(context, progress, cancellationToken);
        }
    }

    private static IReadOnlyList<BuildNode> TopologicalSort(BuildGraph graph)
    {
        var ordered = new List<BuildNode>();
        var visited = new Dictionary<string, VisitState>(StringComparer.OrdinalIgnoreCase);

        foreach (var node in graph.Nodes.Values)
            Visit(node);

        return ordered;

        void Visit(BuildNode node)
        {
            if (visited.TryGetValue(node.Id, out var state))
            {
                if (state == VisitState.Visiting)
                    throw new InvalidOperationException($"Cycle detected in build graph at node '{node.Id}'.");
                if (state == VisitState.Visited)
                    return;
            }

            visited[node.Id] = VisitState.Visiting;
            foreach (var dependencyId in node.Dependencies)
                Visit(graph.GetNode(dependencyId));

            visited[node.Id] = VisitState.Visited;
            ordered.Add(node);
        }
    }

    private enum VisitState
    {
        Visiting,
        Visited
    }
}
