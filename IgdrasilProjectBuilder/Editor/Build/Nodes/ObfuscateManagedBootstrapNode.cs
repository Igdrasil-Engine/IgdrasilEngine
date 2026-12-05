using IgdrasilEngine.Editor.Build.Graph;

namespace IgdrasilEngine.Editor.Build.Nodes;

public sealed class ObfuscateManagedBootstrapNode : BuildNode
{
    public ObfuscateManagedBootstrapNode() : base("obfuscate-managed-bootstrap", "build-managed-bootstrap")
    {
    }

    public override async Task ExecuteAsync(
        BuildContext context,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var request = context.Request;
        var bootstrapPath = context.GetArtifact<string>("bootstrap-dll-path");

        if (!request.ObfuscateManagedBootstrap)
        {
            progress?.Report("Managed bootstrap obfuscation skipped.");
            context.SetArtifact("obfuscated-bootstrap-path", bootstrapPath);
            return;
        }

        if (string.IsNullOrWhiteSpace(request.ManagedBootstrapObfuscatorCommand))
            throw new InvalidOperationException(
                "Managed bootstrap obfuscation is enabled, but no obfuscator command was provided.");

        var command = request.ManagedBootstrapObfuscatorCommand
            .Replace("{input}", Path.GetFullPath(bootstrapPath), StringComparison.OrdinalIgnoreCase)
            .Replace("{outputDir}", Path.GetFullPath(request.DistributionDirectory), StringComparison.OrdinalIgnoreCase);

        await ProcessRunner.RunAsync(
            OperatingSystem.IsWindows() ? "cmd.exe" : "/bin/sh",
            OperatingSystem.IsWindows() ? ["/d", "/c", command] : ["-c", command],
            request.ProjectRoot,
            progress,
            cancellationToken);

        context.SetArtifact("obfuscated-bootstrap-path", bootstrapPath);
    }
}
