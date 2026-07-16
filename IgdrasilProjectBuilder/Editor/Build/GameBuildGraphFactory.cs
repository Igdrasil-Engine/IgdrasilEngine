using IgdrasilEngine.Editor.Build.Graph;
using IgdrasilEngine.Editor.Build.Nodes;

namespace IgdrasilEngine.Editor.Build;

public static class GameBuildGraphFactory
{
    public static BuildGraph CreateDefault() =>
        Create(
        [
            "build-project",
            "pack-assets",
            "bundle-assemblies",
            "build-managed-bootstrap",
            "obfuscate-managed-bootstrap",
            "build-bootloader",
            "copy-distribution"
        ]);

    public static BuildGraph Create(IReadOnlyCollection<string>? requestedNodeIds)
    {
        var registry = new Dictionary<string, BuildNode>(StringComparer.OrdinalIgnoreCase)
        {
            ["build-project"] = new BuildProjectNode(),
            ["pack-assets"] = new PackAssetsNode(),
            ["bundle-assemblies"] = new BundleAssembliesNode(),
            ["build-managed-bootstrap"] = new BuildManagedBootstrapNode(),
            ["obfuscate-managed-bootstrap"] = new ObfuscateManagedBootstrapNode(),
            ["build-bootloader"] = new BuildLauncherNode(),
            ["copy-distribution"] = new CopyDistributionNode()
        };

        var graph = new BuildGraph();
        var nodeIds = requestedNodeIds is { Count: > 0 }
            ? requestedNodeIds
            : registry.Keys.ToArray();

        foreach (var nodeId in nodeIds)
            AddWithDependencies(nodeId);

        return graph;

        void AddWithDependencies(string nodeId)
        {
            if (graph.Nodes.ContainsKey(nodeId))
                return;

            if (!registry.TryGetValue(nodeId, out var node))
                throw new InvalidOperationException($"Build node '{nodeId}' is not supported by the current builder.");

            foreach (var dependencyId in node.Dependencies)
                AddWithDependencies(dependencyId);

            graph.Add(node);
        }
    }
}
