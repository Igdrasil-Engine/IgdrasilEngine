using IgdrasilEngine.Editor.Build.Graph;
using IgdrasilEngine.Editor.Tools;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;

namespace IgdrasilEngine.Editor.Build.Nodes;

public sealed class PackAssetsNode : BuildNode
{
    private readonly ProjectAssetPackager _packager = new();

    public PackAssetsNode() : base("pack-assets", "build-project")
    {
    }

    public override async Task ExecuteAsync(
        BuildContext context,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var request = context.Request;
        var assetDirectory = request.AssetDirectory
                             ?? Path.Combine(
                                 Path.GetDirectoryName(request.TargetProjectPath)
                                 ?? request.ProjectRoot,
                                 "Assets");
        var outputPath = Path.Combine(request.DistributionDirectory, request.RootAssetBundleName);

        if (!request.PackAssets)
        {
            context.SetArtifact("root-asset-bundle-path", string.Empty);
            progress?.Report("Asset packing skipped.");
            return;
        }

        IShaderCompilerLibrary? shaderCompiler = null;
        if (request.PrecompileShaders == true && Directory.Exists(assetDirectory))
        {
            var host = System.Runtime.InteropServices.RuntimeInformation.RuntimeIdentifier;
            var source = await SlangCompilerDeployment.ResolveSourceAsync(request, host, progress, cancellationToken);
            var executable = Path.Combine(source, "bin", OperatingSystem.IsWindows() ? "slangc.exe" : "slangc");
            if (!File.Exists(executable))
                throw new FileNotFoundException($"The host Slang distribution must contain '{executable}'.", executable);
            if (OperatingSystem.IsLinux())
                File.SetUnixFileMode(executable, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute
                    | UnixFileMode.GroupRead | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherExecute);
            shaderCompiler = VulkanShaderCompilerLibraryFactory.CreateDefault(executable);
            progress?.Report($"Precompiling Vulkan shader assets with host Slang ({host}); target {request.RuntimeIdentifier ?? "host"}.");
        }

        if (Directory.Exists(assetDirectory))
        {
            _packager.Pack(new AssetPackRequest
            {
                AssetDirectory = assetDirectory,
                OutputDirectory = request.DistributionDirectory,
                RootBundleName = request.RootAssetBundleName,
                PackingRules = request.AssetPackingRules,
                VulkanShaderCompiler = shaderCompiler
            });
            progress?.Report($"Packed assets from '{assetDirectory}' into '{outputPath}'.");
        }
        else
        {
            _packager.Pack(new AssetPackRequest
            {
                AssetDirectory = assetDirectory,
                OutputDirectory = request.DistributionDirectory,
                RootBundleName = request.RootAssetBundleName,
                PackingRules = request.AssetPackingRules
            });
            progress?.Report($"Asset directory '{assetDirectory}' was not found. Created empty root bundle '{outputPath}'.");
        }

        context.SetArtifact("root-asset-bundle-path", outputPath);
    }
}
