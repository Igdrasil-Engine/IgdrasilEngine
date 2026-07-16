using IgdrasilEngine.Editor.Build.Graph;

namespace IgdrasilEngine.Editor.Build.Nodes;

public sealed class BundleAssembliesNode : BuildNode
{
    private readonly ProjectAssemblyBundler _bundler = new();

    public BundleAssembliesNode() : base("bundle-assemblies", "build-project")
    {
    }

    public override Task ExecuteAsync(
        BuildContext context,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var request = context.Request;
        if (!request.BundleAssemblies)
        {
            context.SetArtifact("assembly-bundle-path", string.Empty);
            context.SetArtifact("bundled-assemblies", Array.Empty<string>());
            return Task.CompletedTask;
        }

        Directory.CreateDirectory(request.DistributionDirectory);

        var result = _bundler.Bundle(new AssemblyBundleRequest
        {
            InputDirectory = context.GetArtifact<string>("staging-directory"),
            OutputFilePath = Path.Combine(request.DistributionDirectory, request.AssemblyBundleName),
            Encrypt = request.EncryptAssemblyBundle,
            Secret = request.BundleSecret,
            ExcludedAssemblyNames = request.ExcludedAssemblyNames
        });

        context.SetArtifact("assembly-bundle-path", result.OutputFilePath);
        context.SetArtifact("bundled-assemblies", result.BundledAssemblies);
        progress?.Report($"Bundled assemblies: {result.BundledAssemblies.Count}");
        return Task.CompletedTask;
    }
}
