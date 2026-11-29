using IgdrasilEngine.Editor.Build.Graph;

namespace IgdrasilEngine.Editor.Build.Nodes;

public sealed class CopyDistributionNode : BuildNode
{
    public CopyDistributionNode() : base("copy-distribution", "build-project", "bundle-assemblies", "obfuscate-managed-bootstrap", "build-bootloader")
    {
    }

    public override async Task ExecuteAsync(
        BuildContext context,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var request = context.Request;
        Directory.CreateDirectory(request.DistributionDirectory);
        var entryAssemblyName = context.GetArtifact<string>("entry-assembly-name");
        var bootstrapAssemblyName = context.GetArtifact<string>("bootstrap-assembly-name");
        var bootloaderName = request.BootloaderName;

        var bundledAssemblies = context.GetArtifact<IReadOnlyList<string>>("bundled-assemblies");
        var bundledNames = bundledAssemblies
            .Select(Path.GetFileName)
            .OfType<string>()
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        PruneDistributionDirectory(request, bundledNames, entryAssemblyName, bootstrapAssemblyName, bootloaderName);

        var copiedFiles = new List<string>();
        foreach (var file in Directory.GetFiles(request.StagingDirectory, "*", SearchOption.AllDirectories))
        {
            var relativePath = Path.GetRelativePath(request.StagingDirectory, file);
            if (ShouldSkipDistributionPath(relativePath))
                continue;

            var fileName = Path.GetFileName(file);
            if (request.BuildBootloader && BelongsToBundledAssembly(relativePath, fileName, bundledNames))
                continue;

            if (request.BuildBootloader && IsUnusedManagedEntryArtifact(fileName, entryAssemblyName, bootloaderName))
                continue;

            if (IsBootstrapArtifact(relativePath, fileName, bootstrapAssemblyName))
                continue;

            var destinationPath = Path.Combine(request.DistributionDirectory, relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);
            File.Copy(file, destinationPath, overwrite: true);
            copiedFiles.Add(destinationPath);
        }

        copiedFiles.AddRange(await ForgeRuntimeDeployment.CopyAsync(request, progress, cancellationToken));
        copiedFiles.AddRange(await SlangCompilerDeployment.CopyAsync(request, progress, cancellationToken));
        copiedFiles.AddRange(await PoclRuntimeDeployment.CopyAsync(request, progress, cancellationToken));
        var bundleSlang = request.BundleSlangCompiler ?? (request.UseForgeRuntime && request.PrecompileShaders != true);
        if (!BuildTarget.IsLinux(request.RuntimeIdentifier)
            && (bundleSlang || request.SelfContained == true && (request.BuildBootloader || request.UseForgeRuntime)))
        {
            var nativeDirectories = new List<string> { request.DistributionDirectory };
            if (request.SelfContained == true) nativeDirectories.Add(Path.Combine(request.DistributionDirectory, "runtime"));
            if (bundleSlang) nativeDirectories.Add(Path.Combine(request.DistributionDirectory, "tools", "slang", "bin"));
            copiedFiles.AddRange(WindowsCppRuntimeDeployment.Copy(request, nativeDirectories));
        }
        context.SetArtifact("copied-files", copiedFiles);
        progress?.Report($"Copied runtime files: {copiedFiles.Count}");
    }

    private static void PruneDistributionDirectory(
        ProjectBuildRequest request,
        IReadOnlySet<string> bundledNames,
        string entryAssemblyName,
        string bootstrapAssemblyName,
        string bootloaderName)
    {
        foreach (var file in Directory.GetFiles(request.DistributionDirectory, "*", SearchOption.AllDirectories))
        {
            var relativePath = Path.GetRelativePath(request.DistributionDirectory, file);
            if (request.SelfContained == true && relativePath.StartsWith("runtime" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                continue;
            var fileName = Path.GetFileName(file);
            if (ShouldSkipDistributionPath(relativePath)
                || (request.BuildBootloader && BelongsToBundledAssembly(relativePath, fileName, bundledNames))
                || (request.BuildBootloader && IsUnusedManagedEntryArtifact(fileName, entryAssemblyName, bootloaderName))
                || IsRemovableBootstrapArtifact(fileName, bootstrapAssemblyName))
            {
                File.Delete(file);
            }
        }
    }

    private static bool IsUnusedManagedEntryArtifact(string fileName, string entryAssemblyName, string bootloaderName)
    {
        if (fileName.Equals($"{bootloaderName}.exe", StringComparison.OrdinalIgnoreCase)
            || fileName.Equals($"{bootloaderName}.pdb", StringComparison.OrdinalIgnoreCase)
            || fileName.Equals($"{bootloaderName}.lib", StringComparison.OrdinalIgnoreCase)
            || fileName.Equals($"{bootloaderName}.exp", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return fileName.Equals($"{entryAssemblyName}.dll", StringComparison.OrdinalIgnoreCase)
               || fileName.Equals($"{entryAssemblyName}.deps.json", StringComparison.OrdinalIgnoreCase)
               || fileName.Equals($"{entryAssemblyName}.runtimeconfig.json", StringComparison.OrdinalIgnoreCase)
               || fileName.Equals($"{entryAssemblyName}.pdb", StringComparison.OrdinalIgnoreCase)
               || fileName.Equals($"{entryAssemblyName}.xml", StringComparison.OrdinalIgnoreCase)
               || fileName.Equals($"{entryAssemblyName}.exe", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsBootstrapArtifact(string relativePath, string fileName, string bootstrapAssemblyName)
    {
        if (relativePath.StartsWith("managed-bootstrap", StringComparison.OrdinalIgnoreCase))
            return true;

        return fileName.Equals($"{bootstrapAssemblyName}.dll", StringComparison.OrdinalIgnoreCase)
               || fileName.Equals($"{bootstrapAssemblyName}.deps.json", StringComparison.OrdinalIgnoreCase)
               || fileName.Equals($"{bootstrapAssemblyName}.runtimeconfig.json", StringComparison.OrdinalIgnoreCase)
               || fileName.Equals($"{bootstrapAssemblyName}.exe", StringComparison.OrdinalIgnoreCase)
               || fileName.Equals($"{bootstrapAssemblyName}.pdb", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsRemovableBootstrapArtifact(string fileName, string bootstrapAssemblyName)
    {
        return fileName.Equals($"{bootstrapAssemblyName}.exe", StringComparison.OrdinalIgnoreCase)
               || fileName.Equals($"{bootstrapAssemblyName}.pdb", StringComparison.OrdinalIgnoreCase)
               || fileName.Equals($"{bootstrapAssemblyName}.xml", StringComparison.OrdinalIgnoreCase);
    }

    private static bool ShouldSkipDistributionPath(string relativePath)
    {
        return relativePath.Equals("build-bootloader.cmd", StringComparison.OrdinalIgnoreCase)
               || relativePath.Equals("bootloader.config.json", StringComparison.OrdinalIgnoreCase)
               || relativePath.StartsWith("_launcher", StringComparison.OrdinalIgnoreCase)
               || relativePath.StartsWith(".igdrasil", StringComparison.OrdinalIgnoreCase)
               || relativePath.StartsWith("ref", StringComparison.OrdinalIgnoreCase);
    }

    private static bool BelongsToBundledAssembly(string relativePath, string fileName, IReadOnlySet<string> bundledNames)
    {
        if (relativePath.StartsWith("ref", StringComparison.OrdinalIgnoreCase))
            return false;

        if (!IsBundledArtifactFile(fileName))
            return false;

        var stem = GetArtifactStem(fileName);
        return bundledNames.Contains($"{stem}.dll");
    }

    private static bool IsBundledArtifactFile(string fileName)
    {
        return fileName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)
               || fileName.EndsWith(".deps.json", StringComparison.OrdinalIgnoreCase)
               || fileName.EndsWith(".runtimeconfig.json", StringComparison.OrdinalIgnoreCase)
               || fileName.EndsWith(".pdb", StringComparison.OrdinalIgnoreCase)
               || fileName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase);
    }

    private static string GetArtifactStem(string fileName)
    {
        if (fileName.EndsWith(".deps.json", StringComparison.OrdinalIgnoreCase))
            return fileName[..^".deps.json".Length];

        if (fileName.EndsWith(".runtimeconfig.json", StringComparison.OrdinalIgnoreCase))
            return fileName[..^".runtimeconfig.json".Length];

        return Path.GetFileNameWithoutExtension(fileName);
    }
}
