using IgdrasilEngine.Editor.Build.Graph;

namespace IgdrasilEngine.Editor.Build;

public sealed class ProjectBuildPipeline
{
    private readonly BuildExecutor _executor = new();
    private readonly ProjectBuildManifestLoader _manifestLoader = new();

    public async Task<ProjectBuildResult> BuildAsync(
        ProjectBuildRequest request,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var effectiveRequest = BuildEffectiveRequest(request, progress);
        ValidateRequest(effectiveRequest);
        PrepareOutputDirectories(effectiveRequest, progress);

        var context = new BuildContext(effectiveRequest);
        var manifestPath = _manifestLoader.ResolveManifestPath(effectiveRequest);
        var manifest = _manifestLoader.Load(manifestPath);
        var graph = GameBuildGraphFactory.Create(manifest?.Nodes, manifest?.NodeGraph);

        await _executor.ExecuteAsync(graph, context, progress, cancellationToken);

        var bundledAssemblies = context.TryGetArtifact<IReadOnlyList<string>>("bundled-assemblies", out var bundled)
            ? bundled ?? Array.Empty<string>()
            : Array.Empty<string>();
        var copiedFiles = context.TryGetArtifact<List<string>>("copied-files", out var copied)
            ? copied ?? []
            : [];
        var assemblyBundlePath = context.TryGetArtifact<string>("assembly-bundle-path", out var assemblyBundle)
            ? assemblyBundle ?? string.Empty
            : string.Empty;
        var launcherPath = context.TryGetArtifact<string>("bootloader-path", out var bootloader)
            ? bootloader ?? string.Empty
            : string.Empty;
        var bootstrapPath = context.TryGetArtifact<string>("bootstrap-dll-path", out var bootstrap)
            ? bootstrap ?? string.Empty
            : string.Empty;

        return new ProjectBuildResult
        {
            StagingDirectory = effectiveRequest.StagingDirectory,
            DistributionDirectory = effectiveRequest.DistributionDirectory,
            EntryAssemblyName = context.GetArtifact<string>("entry-assembly-name"),
            AssemblyBundlePath = string.IsNullOrWhiteSpace(assemblyBundlePath) ? null : assemblyBundlePath,
            BootloaderPath = string.IsNullOrWhiteSpace(launcherPath) ? null : launcherPath,
            BootstrapPath = string.IsNullOrWhiteSpace(bootstrapPath) ? null : bootstrapPath,
            BundledAssemblies = bundledAssemblies,
            CopiedFiles = copiedFiles
        };
    }

    private ProjectBuildRequest BuildEffectiveRequest(ProjectBuildRequest request, IProgress<string>? progress)
    {
        var manifestPath = _manifestLoader.ResolveManifestPath(request);
        var manifest = _manifestLoader.Load(manifestPath);
        if (manifestPath is not null)
            progress?.Report($"Using build manifest '{manifestPath}'.");

        var defaultGameName = Path.GetFileNameWithoutExtension(request.TargetProjectPath);
        var manifestGameName = string.IsNullOrWhiteSpace(manifest?.GameName) ? null : manifest.GameName;
        var gameName = string.IsNullOrWhiteSpace(request.GameName)
            ? manifestGameName ?? defaultGameName
            : request.GameName;

        return new ProjectBuildRequest
        {
            TargetProjectPath = request.TargetProjectPath,
            ProjectRoot = request.ProjectRoot,
            StagingDirectory = request.StagingDirectory,
            DistributionDirectory = request.DistributionDirectory,
            Configuration = request.Configuration,
            PackAssets = manifest?.PackAssets ?? request.PackAssets,
            BundleAssemblies = manifest?.BundleAssemblies ?? request.BundleAssemblies,
            BuildBootloader = manifest?.BuildBootloader ?? request.BuildBootloader,
            UseHostFxrBootloader = manifest?.UseHostFxrBootloader ?? request.UseHostFxrBootloader,
            EncryptAssemblyBundle = manifest?.EncryptAssemblyBundle ?? request.EncryptAssemblyBundle,
            ObfuscateManagedBootstrap = manifest?.ObfuscateManagedBootstrap ?? request.ObfuscateManagedBootstrap,
            AssemblyBundleName = string.IsNullOrWhiteSpace(manifest?.AssemblyBundleName) ? request.AssemblyBundleName : manifest.AssemblyBundleName,
            BootloaderName = string.IsNullOrWhiteSpace(manifest?.BootloaderName) ? request.BootloaderName : manifest.BootloaderName,
            BootstrapAssemblyName = string.IsNullOrWhiteSpace(manifest?.BootstrapAssemblyName) ? request.BootstrapAssemblyName : manifest.BootstrapAssemblyName,
            GameName = gameName,
            WindowTitle = string.IsNullOrWhiteSpace(manifest?.WindowTitle) ? (string.IsNullOrWhiteSpace(request.WindowTitle) ? gameName : request.WindowTitle) : manifest.WindowTitle,
            WindowWidth = manifest?.WindowWidth ?? request.WindowWidth,
            WindowHeight = manifest?.WindowHeight ?? request.WindowHeight,
            RootAssetBundleName = string.IsNullOrWhiteSpace(manifest?.RootAssetBundleName) ? request.RootAssetBundleName : manifest.RootAssetBundleName,
            AssetDirectory = string.IsNullOrWhiteSpace(manifest?.AssetDirectory) ? request.AssetDirectory : ResolveAssetDirectory(manifest.AssetDirectory, request.TargetProjectPath),
            AssetPackingRules = manifest?.AssetPackingRules is { Length: > 0 }
                ? manifest.AssetPackingRules
                : request.AssetPackingRules,
            ManagedBootstrapObfuscatorCommand = string.IsNullOrWhiteSpace(manifest?.ManagedBootstrapObfuscatorCommand)
                ? request.ManagedBootstrapObfuscatorCommand
                : manifest.ManagedBootstrapObfuscatorCommand,
            BundleSecret = request.BundleSecret,
            NativeBootloaderProjectDirectory = request.NativeBootloaderProjectDirectory,
            UseForgeRuntime = manifest?.UseForgeRuntime ?? request.UseForgeRuntime,
            BifrostNativeLibraryPath = string.IsNullOrWhiteSpace(manifest?.BifrostNativeLibraryPath)
                ? request.BifrostNativeLibraryPath
                : ResolveAssetDirectory(manifest.BifrostNativeLibraryPath, request.TargetProjectPath),
            ExcludedAssemblyNames = manifest?.ExcludedAssemblyNames is { Length: > 0 }
                ? manifest.ExcludedAssemblyNames
                : request.ExcludedAssemblyNames,
            BuildManifestPath = manifestPath
        };
    }

    private static string ResolveAssetDirectory(string assetDirectory, string targetProjectPath)
    {
        if (Path.IsPathRooted(assetDirectory))
            return assetDirectory;

        var projectDirectory = Path.GetDirectoryName(targetProjectPath)
                               ?? Directory.GetCurrentDirectory();
        return Path.GetFullPath(Path.Combine(projectDirectory, assetDirectory));
    }

    private static void ValidateRequest(ProjectBuildRequest request)
    {
        if (request.BundleAssemblies && request.EncryptAssemblyBundle && string.IsNullOrWhiteSpace(request.BundleSecret))
            throw new InvalidOperationException("A bundle secret is required when encrypted assembly bundles are enabled.");
        if (request.UseForgeRuntime && !File.ReadAllText(request.TargetProjectPath).Contains("IgdrasilRuntime", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Forge builds must reference IgdrasilRuntime. Set useForgeRuntime to false only for an explicit legacy project.");
    }

    private static void PrepareOutputDirectories(ProjectBuildRequest request, IProgress<string>? progress)
    {
        RecreateDirectory(request.StagingDirectory, progress, "staging");
        RecreateDirectory(request.DistributionDirectory, progress, "distribution");
    }

    private static void RecreateDirectory(string path, IProgress<string>? progress, string displayName)
    {
        if (Directory.Exists(path))
        {
            progress?.Report($"Cleaning {displayName} directory '{path}'...");
            Directory.Delete(path, recursive: true);
        }

        Directory.CreateDirectory(path);
    }
}
