using IgdrasilEngine.Editor.Build.Graph;

namespace IgdrasilEngine.Editor.Build.Nodes;

public sealed class BuildLauncherNode : BuildNode
{
    private readonly ProjectLauncherBuilder _launcherBuilder = new();

    public BuildLauncherNode() : base("build-bootloader", "build-project", "bundle-assemblies", "build-managed-bootstrap")
    {
    }

    public override async Task ExecuteAsync(
        BuildContext context,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var request = context.Request;
        if (!request.BuildBootloader)
        {
            context.SetArtifact("bootloader-path", string.Empty);
            return;
        }

        var bootloaderProjectDirectory = request.NativeBootloaderProjectDirectory
                                         ?? Path.Combine(request.ProjectRoot, "IgdrasilBootloader");
        var bootloaderProjectFilePath = Path.Combine(bootloaderProjectDirectory, "IgdrasilBootloader.vcxproj");
        var bootstrapDirectory = Path.GetDirectoryName(context.GetArtifact<string>("bootstrap-dll-path"))!;
        if (!File.Exists(bootloaderProjectFilePath))
            throw new FileNotFoundException("IgdrasilBootloader.vcxproj was not found for native bootloader generation.", bootloaderProjectFilePath);

        var launcherPath = await _launcherBuilder.BuildAsync(
            new LauncherBuildRequest
            {
                ProjectDirectory = bootloaderProjectDirectory,
                ProjectFilePath = bootloaderProjectFilePath,
                OutputDirectory = request.DistributionDirectory,
                BootloaderName = request.BootloaderName,
                EntryAssemblyName = context.GetArtifact<string>("bootstrap-assembly-name"),
                BundleFileName = request.AssemblyBundleName,
                BootstrapDllPath = context.GetArtifact<string>("bootstrap-dll-path"),
                BootstrapDepsJsonPath = Path.Combine(bootstrapDirectory, $"{request.BootstrapAssemblyName}.deps.json"),
                BootstrapRuntimeConfigPath = Path.Combine(bootstrapDirectory, $"{request.BootstrapAssemblyName}.runtimeconfig.json"),
                BootstrapSupportFilePaths = context.GetArtifact<string[]>("bootstrap-support-files"),
                UseHostFxrBootloader = request.UseHostFxrBootloader,
                Configuration = request.Configuration,
                RuntimeIdentifier = request.RuntimeIdentifier,
                WslDistribution = request.WslDistribution,
                SelfContained = request.SelfContained == true
            },
            progress,
            cancellationToken);

        context.SetArtifact("bootloader-path", launcherPath);
    }
}
