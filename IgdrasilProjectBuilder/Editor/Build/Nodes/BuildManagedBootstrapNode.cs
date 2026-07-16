using IgdrasilEngine.Editor.Build.Graph;

namespace IgdrasilEngine.Editor.Build.Nodes;

public sealed class BuildManagedBootstrapNode : BuildNode
{
    private readonly ManagedBootstrapBuilder _bootstrapBuilder = new();

    public BuildManagedBootstrapNode() : base("build-managed-bootstrap", "build-project", "bundle-assemblies")
    {
    }

    public override async Task ExecuteAsync(
        BuildContext context,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var request = context.Request;
        var entryAssemblyName = context.GetArtifact<string>("entry-assembly-name");
        var bootstrapAssemblyName = request.BootstrapAssemblyName;
        var windowTitle = string.IsNullOrWhiteSpace(request.WindowTitle)
            ? request.GameName
            : request.WindowTitle;

        var bootstrapPath = await _bootstrapBuilder.BuildAsync(
            new ManagedBootstrapBuildRequest
            {
                OutputDirectory = request.DistributionDirectory,
                BootstrapProjectPath = Path.Combine(request.ProjectRoot, "IgdrasilManagedBootstrap", "IgdrasilManagedBootstrap.csproj"),
                BootstrapAssemblyName = bootstrapAssemblyName,
                GameAssemblyName = entryAssemblyName,
                BundleFileName = request.AssemblyBundleName,
                BundleSecret = request.BundleSecret ?? string.Empty,
                WindowTitle = windowTitle,
                WindowWidth = request.WindowWidth,
                WindowHeight = request.WindowHeight,
                BundleEncrypted = request.EncryptAssemblyBundle,
                Configuration = request.Configuration
            },
            progress,
            cancellationToken);

        context.SetArtifact("bootstrap-dll-path", bootstrapPath);
        context.SetArtifact("bootstrap-assembly-name", bootstrapAssemblyName);
        context.SetArtifact(
            "bootstrap-support-files",
            Directory.GetFiles(request.DistributionDirectory)
                .Where(path => IsBootstrapSupportFile(path, bootstrapAssemblyName))
                .ToArray());
    }

    private static bool IsBootstrapSupportFile(string path, string bootstrapAssemblyName)
    {
        var fileName = Path.GetFileName(path);
        if (fileName.Equals($"{bootstrapAssemblyName}.dll", StringComparison.OrdinalIgnoreCase)
            || fileName.Equals($"{bootstrapAssemblyName}.deps.json", StringComparison.OrdinalIgnoreCase)
            || fileName.Equals($"{bootstrapAssemblyName}.runtimeconfig.json", StringComparison.OrdinalIgnoreCase)
            || fileName.Equals($"{bootstrapAssemblyName}.pdb", StringComparison.OrdinalIgnoreCase)
            || fileName.Equals($"{bootstrapAssemblyName}.exe", StringComparison.OrdinalIgnoreCase)
            || fileName.Equals($"{bootstrapAssemblyName}.xml", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return fileName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)
               || fileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase);
    }
}
