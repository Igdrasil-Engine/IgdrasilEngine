namespace IgdrasilEngine.Editor.Build;

/// <summary>Deploys Forge's native runtime for packaged builds and direct project launches.</summary>
public static class ForgeRuntimeDeployment
{
    /// <summary>Builds missing native libraries for the requested target and configuration, then deploys Bifrost and GLFW.</summary>
    /// <param name="request">Native source, configuration and output settings.</param>
    /// <param name="progress">Build output receiver.</param>
    /// <param name="cancellationToken">Cancels native compilation and deployment.</param>
    /// <returns>Deployed native library paths.</returns>
    public static async Task<IReadOnlyList<string>> CopyAsync(ProjectBuildRequest request,
        IProgress<string>? progress = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        if (!request.UseForgeRuntime) return [];
        await BifrostNativeBuilder.EnsureAsync(request, ResolveSource(request, progress), progress, cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        return Copy(request);
    }

    private static string ResolveSource(ProjectBuildRequest request, IProgress<string>? progress = null)
    {
        var linux = BuildTarget.IsLinux(request.RuntimeIdentifier);
        var runtimeIdentifier = request.RuntimeIdentifier ?? (linux ? "linux-x64" : "win-x64");
        var libraryName = linux ? "libBifrost.so" : "Bifrost.dll";
        var defaultSource = Path.Combine(request.ProjectRoot, "Bifrost", "bin", linux ? runtimeIdentifier : "x64", request.Configuration, libraryName);
        var source = string.IsNullOrWhiteSpace(request.BifrostNativeLibraryPath)
            ? defaultSource
            : request.BifrostNativeLibraryPath
                .Replace("$(Configuration)", request.Configuration, StringComparison.OrdinalIgnoreCase)
                .Replace("$(RuntimeIdentifier)", runtimeIdentifier, StringComparison.OrdinalIgnoreCase)
                .Replace("$(NativeLibraryName)", libraryName, StringComparison.OrdinalIgnoreCase);
        if (linux && source.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
        {
            progress?.Report($"Ignoring Windows Bifrost library '{source}' for {runtimeIdentifier}. Using automatic native build output '{defaultSource}'.");
            source = defaultSource;
        }
        if (linux && !source.EndsWith(".so", StringComparison.Ordinal))
            throw new ArgumentException("Linux targets require a .so Bifrost library. Use $(RuntimeIdentifier)/$(Configuration)/$(NativeLibraryName) in bifrostNativeLibraryPath or omit it to use automatic defaults.");
        var projectDirectory = Path.GetDirectoryName(Path.GetFullPath(request.TargetProjectPath))!;
        return Path.GetFullPath(source, projectDirectory);
    }

    /// <summary>Copies target-specific Bifrost and GLFW libraries after validating that both sources exist.</summary>
    /// <param name="request">Build settings, source path and destination directory.</param>
    /// <returns>The deployed library paths, or an empty list for legacy projects.</returns>
    /// <exception cref="FileNotFoundException">A required native library is missing.</exception>
    public static IReadOnlyList<string> Copy(ProjectBuildRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!request.UseForgeRuntime)
            return [];

        var source = ResolveSource(request);
        var linux = BuildTarget.IsLinux(request.RuntimeIdentifier);
        var libraryName = linux ? "libBifrost.so" : "Bifrost.dll";
        var glfwName = linux ? "libglfw.so.3" : "glfw3.dll";
        var glfwSource = Path.Combine(Path.GetDirectoryName(source)!, glfwName);
        if (!File.Exists(source))
            throw new FileNotFoundException($"Forge requires {libraryName}. Build Bifrost {request.RuntimeIdentifier ?? "x64"} {request.Configuration} or set bifrostNativeLibraryPath.", source);
        if (!File.Exists(glfwSource))
            throw new FileNotFoundException($"Forge requires {glfwName} beside the configured {libraryName}.", glfwSource);

        Directory.CreateDirectory(request.DistributionDirectory);
        var copiedFiles = new List<string>();
        foreach (var (sourcePath, fileName) in new[] { (source, libraryName), (glfwSource, glfwName) })
        {
            var destination = Path.GetFullPath(Path.Combine(request.DistributionDirectory, fileName));
            var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            if (!sourcePath.Equals(destination, comparison))
                File.Copy(sourcePath, destination, overwrite: true);
            copiedFiles.Add(destination);
        }
        return copiedFiles;
    }
}
