using IgdrasilEngine.Editor.Build.Graph;
using IgdrasilEngine.Editor.Build.Nodes;

namespace IgdrasilEngine.Editor.Build;

public static class GameBuildGraphFactory
{
    public static BuildGraph CreateDefault() =>
        Create(nodeIds:
        [
            "build-project",
            "pack-assets",
            "bundle-assemblies",
            "build-managed-bootstrap",
            "obfuscate-managed-bootstrap",
            "build-bootloader",
            "copy-distribution"
        ]);

    public static BuildGraph Create(
        IReadOnlyCollection<string>? nodeIds = null,
        IReadOnlyCollection<ProjectBuildNodeManifest>? nodeGraph = null)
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
        var configuredNodes = nodeGraph?
            .Where(node => !string.IsNullOrWhiteSpace(node.Id))
            .ToDictionary(node => node.Id, StringComparer.OrdinalIgnoreCase);
        var requestedNodeIds = nodeGraph is { Count: > 0 }
            ? nodeGraph.Where(node => node.Enabled).Select(node => node.Id).ToArray()
            : nodeIds is { Count: > 0 }
                ? nodeIds
                : registry.Keys.ToArray();

        foreach (var nodeId in requestedNodeIds)
            AddWithDependencies(nodeId);

        return graph;

        void AddWithDependencies(string nodeId)
        {
            if (graph.Nodes.ContainsKey(nodeId))
                return;

            if (configuredNodes is not null
                && configuredNodes.TryGetValue(nodeId, out var configuredNode)
                && !configuredNode.Enabled)
            {
                throw new InvalidOperationException(
                    $"Build node '{nodeId}' is disabled in the project manifest but is required by the selected graph.");
            }

            if (!registry.TryGetValue(nodeId, out var node))
                throw new InvalidOperationException($"Build node '{nodeId}' is not supported by the current builder.");

            var dependencyIds = configuredNodes is not null
                                && configuredNodes.TryGetValue(nodeId, out configuredNode)
                                && configuredNode.DependsOn is { Length: > 0 }
                ? configuredNode.DependsOn
                : node.Dependencies;

            foreach (var dependencyId in dependencyIds)
                AddWithDependencies(dependencyId);

            graph.Add(new ConfigurableBuildNode(node, dependencyIds));
        }
    }
}
