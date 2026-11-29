using System.Runtime.InteropServices;

namespace IgdrasilEngine.Editor.Build;

/// <summary>Packages the target-specific Slang release, including libraries, standard modules and notices.</summary>
public static class SlangCompilerDeployment
{
    /// <summary>Copies a local distribution or downloads the pinned official package into the tool cache.</summary>
    /// <param name="request">Target, source override and distribution settings.</param>
    /// <param name="progress">Receives compiler packaging and download messages.</param>
    /// <param name="cancellationToken">Cancels downloading and copying.</param>
    /// <returns>Paths deployed under tools/slang, or no files when packaging is disabled.</returns>
    public static async Task<IReadOnlyList<string>> CopyAsync(ProjectBuildRequest request,
        IProgress<string>? progress = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        if (!(request.BundleSlangCompiler ?? (request.UseForgeRuntime && request.PrecompileShaders != true))) return [];
        var runtimeIdentifier = request.RuntimeIdentifier ?? RuntimeInformation.RuntimeIdentifier;
        BuildTarget.Validate(runtimeIdentifier);
        var source = await ResolveSourceAsync(request, runtimeIdentifier, progress, cancellationToken);
        var executableName = runtimeIdentifier == "linux-x64" ? "slangc" : "slangc.exe";
        if (!File.Exists(Path.Combine(source, "bin", executableName)))
            throw new FileNotFoundException($"The {runtimeIdentifier} Slang distribution must contain bin/{executableName}.", source);
        var destination = Path.GetFullPath(Path.Combine(request.DistributionDirectory, "tools", "slang"));
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var sourceRoot = Path.GetFullPath(source);
        if (destination.Equals(sourceRoot, comparison) || destination.StartsWith(sourceRoot + Path.DirectorySeparatorChar, comparison)
            || sourceRoot.StartsWith(destination + Path.DirectorySeparatorChar, comparison))
            throw new ArgumentException("The Slang source and deployment directories must not overlap.");
        var files = new List<string>();
        CopyDirectory(sourceRoot, destination);
        if (runtimeIdentifier == "linux-x64")
        {
            var compiler = await LinuxNativeToolchain.PathAsync(Path.Combine(destination, "bin", executableName), request.WslDistribution, cancellationToken);
            await LinuxNativeToolchain.RunAsync("chmod", ["+x", compiler], request.ProjectRoot, request.WslDistribution, progress, cancellationToken);
        }
        progress?.Report($"Packaged Slang for {runtimeIdentifier}: {destination}");
        return files;

        void CopyDirectory(string from, string to)
        {
            Directory.CreateDirectory(to);
            foreach (var file in Directory.GetFiles(from))
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (Path.GetFileName(file) == ".complete") continue;
                var target = Path.Combine(to, Path.GetFileName(file));
                File.Copy(file, target, overwrite: true);
                files.Add(target);
            }
            foreach (var child in Directory.GetDirectories(from))
            {
                if ((File.GetAttributes(child) & FileAttributes.ReparsePoint) != 0)
                    throw new InvalidDataException("Directory links are not supported in a local Slang distribution.");
                CopyDirectory(child, Path.Combine(to, Path.GetFileName(child)));
            }
        }
    }

    internal static Task<string> ResolveSourceAsync(ProjectBuildRequest request, string runtimeIdentifier,
        IProgress<string>? progress, CancellationToken cancellationToken) =>
        string.IsNullOrWhiteSpace(request.SlangDistributionDirectory)
            ? SlangPackageCache.GetAsync(request, runtimeIdentifier, progress, cancellationToken)
            : Task.FromResult(Path.GetFullPath(
                request.SlangDistributionDirectory.Replace("$(RuntimeIdentifier)", runtimeIdentifier, StringComparison.OrdinalIgnoreCase),
                Path.GetDirectoryName(Path.GetFullPath(request.TargetProjectPath))!));
}
