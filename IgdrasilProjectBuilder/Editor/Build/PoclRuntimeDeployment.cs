using System.Runtime.InteropServices;

namespace IgdrasilEngine.Editor.Build;

/// <summary>Packages a private CPU OpenCL implementation without installing drivers on the player's machine.</summary>
public static class PoclRuntimeDeployment
{
    /// <summary>Copies the complete target-specific PoCL distribution and dependencies when enabled.</summary>
    /// <param name="request">Build configuration and optional local runtime override.</param>
    /// <param name="progress">Receives download and deployment progress.</param>
    /// <param name="cancellationToken">Cancels preparation or copying.</param>
    /// <returns>All deployed file paths.</returns>
    public static async Task<IReadOnlyList<string>> CopyAsync(ProjectBuildRequest request,
        IProgress<string>? progress = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.BundlePocl != true) return [];
        var runtime = request.RuntimeIdentifier ?? RuntimeInformation.RuntimeIdentifier;
        BuildTarget.Validate(runtime);
        var source = string.IsNullOrWhiteSpace(request.PoclDistributionDirectory)
            ? await PoclPackageCache.GetAsync(request, runtime, progress, cancellationToken)
            : Path.GetFullPath(request.PoclDistributionDirectory.Replace("$(RuntimeIdentifier)", runtime, StringComparison.OrdinalIgnoreCase),
                Path.GetDirectoryName(Path.GetFullPath(request.TargetProjectPath))!);
        var destination = Path.GetFullPath(Path.Combine(request.DistributionDirectory, "tools", "pocl"));
        source = Path.GetFullPath(source);
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (source.Equals(destination, comparison) || source.StartsWith(destination + Path.DirectorySeparatorChar, comparison)
            || destination.StartsWith(source + Path.DirectorySeparatorChar, comparison))
            throw new ArgumentException("PoCL source and distribution directories must not overlap.");
        var required = runtime == "win-x64" ? new[] { "bin/pocl.dll", "bin/IgdrasilOpenCL.dll", "share/pocl" }
            : new[] { "lib/libpocl.so.2", "lib/libOpenCL.so.1", "lib/pocl", "share/pocl", "bin/clang-19", "bin/ld.lld", "bin/ld" };
        foreach (var relative in required)
            if (!Path.Exists(Path.Combine(source, relative))) throw new FileNotFoundException($"The {runtime} PoCL runtime is incomplete: missing '{relative}'.", source);
        if (runtime == "win-x64")
        {
            CopyTree(source, destination, cancellationToken);
            WindowsCppRuntimeDeployment.Copy(request, [Path.Combine(destination, "bin")]);
        }
        else
        {
            Directory.CreateDirectory(destination);
            var linuxSource = await LinuxNativeToolchain.PathAsync(source, request.WslDistribution, cancellationToken);
            var linuxDestination = await LinuxNativeToolchain.PathAsync(destination, request.WslDistribution, cancellationToken);
            // WSL symlinks cannot be dereferenced reliably by Windows File.Copy.
            await LinuxNativeToolchain.RunAsync("cp", ["-aL", linuxSource + "/.", linuxDestination],
                request.ProjectRoot, request.WslDistribution, progress, cancellationToken);
            var marker = Path.Combine(destination, ".complete");
            if (File.Exists(marker)) File.Delete(marker);
            var linuxBin = await LinuxNativeToolchain.PathAsync(Path.Combine(destination, "bin"), request.WslDistribution, cancellationToken);
            await LinuxNativeToolchain.RunAsync("find", [linuxBin, "-type", "f", "-exec", "chmod", "+x", "{}", "+"],
                request.ProjectRoot, request.WslDistribution, progress, cancellationToken);
        }
        progress?.Report($"Packaged private PoCL CPU runtime: {destination}");
        return Directory.GetFiles(destination, "*", SearchOption.AllDirectories);
    }

    internal static void CopyTree(string source, string destination, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(destination);
        foreach (var file in Directory.GetFiles(source))
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (Path.GetFileName(file) == ".complete") continue;
            // Dereference file aliases, preserving a portable distribution even on Windows filesystems.
            File.Copy(file, Path.Combine(destination, Path.GetFileName(file)), overwrite: true);
        }
        foreach (var directory in Directory.GetDirectories(source))
        {
            if ((File.GetAttributes(directory) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException($"PoCL distributions must not contain directory links: '{directory}'.");
            CopyTree(directory, Path.Combine(destination, Path.GetFileName(directory)), cancellationToken);
        }
    }
}
