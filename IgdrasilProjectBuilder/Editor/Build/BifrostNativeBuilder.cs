using System.Text;
using System.Xml.Linq;

namespace IgdrasilEngine.Editor.Build;

/// <summary>Builds the Forge native runtime using Visual C++ or a Linux CMake toolchain.</summary>
internal static class BifrostNativeBuilder
{
    private static readonly SemaphoreSlim BuildGate = new(1, 1);

    public static async Task EnsureAsync(ProjectBuildRequest request, string libraryPath,
        IProgress<string>? progress, CancellationToken cancellationToken)
    {
        await BuildGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var directory = Path.GetDirectoryName(libraryPath)!;
            if (BuildTarget.IsLinux(request.RuntimeIdentifier))
            {
                if (!File.Exists(libraryPath) || !File.Exists(Path.Combine(directory, "libglfw.so.3")))
                    await BuildLinuxAsync(request, libraryPath, progress, cancellationToken);
                return;
            }
            var project = FindProject(request.ProjectRoot, libraryPath);
            var ownedBuild = project != null && Path.GetFullPath(libraryPath).StartsWith(
                Path.GetDirectoryName(Path.GetFullPath(project))! + Path.DirectorySeparatorChar,
                OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
            var fingerprint = ownedBuild ? BifrostBuildStamp.Compute(project!, request.Configuration) : null;
            if (File.Exists(libraryPath) && File.Exists(Path.Combine(directory, "glfw3.dll")))
            {
                // Explicit third-party/prebuilt libraries are still reusable without
                // a compiler. Engine-owned binaries must match source contents.
                if (!ownedBuild || BifrostBuildStamp.IsCurrent(libraryPath, fingerprint!)) return;
                progress?.Report("Bifrost native build is unverified or stale; rebuilding all Windows objects.");
            }
            if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("Automatic Bifrost builds require Windows and Visual C++.");
            if (project == null)
                throw new FileNotFoundException($"Bifrost source project was not found. Provide '{libraryPath}' with glfw3.dll, or build from an engine checkout containing Bifrost/Bifrost.vcxproj.", libraryPath);
            var msbuild = ProjectLauncherBuilder.FindMsBuildPath()
                ?? throw new InvalidOperationException("MSBuild for C++ was not found. Install Visual Studio C++ Build Tools.");
            var environment = ProjectLauncherBuilder.FindVcEnvironmentScriptPath(msbuild)
                ?? throw new InvalidOperationException("VC++ environment initialization script was not found for the Bifrost build.");
            var projectDirectory = Path.GetDirectoryName(project)!;
            var targets = FindVcTargets(msbuild, project);
            var arguments = new List<string>
            {
                ProjectLauncherBuilder.QuoteForCmd(msbuild), ProjectLauncherBuilder.QuoteForCmd(project), "/t:Rebuild", "/m", "/nologo",
                "/p:Platform=x64", "/p:Configuration=" + ProjectLauncherBuilder.FormatMsBuildPropertyValue(request.Configuration),
                "/p:SolutionDir=" + ProjectLauncherBuilder.FormatMsBuildPropertyValue(ProjectLauncherBuilder.EnsureTrailingSlash(projectDirectory)),
                "/p:OutDir=" + ProjectLauncherBuilder.FormatMsBuildPropertyValue(ProjectLauncherBuilder.EnsureTrailingSlash(directory)),
                "/p:TargetName=" + ProjectLauncherBuilder.FormatMsBuildPropertyValue(Path.GetFileNameWithoutExtension(libraryPath))
            };
            if (targets != null) arguments.Add("/p:VCTargetsPath=" + ProjectLauncherBuilder.FormatMsBuildPropertyValue(ProjectLauncherBuilder.EnsureTrailingSlash(targets)));
            var script = Path.Combine(Path.GetTempPath(), "igdrasil-bifrost-" + Guid.NewGuid().ToString("N") + ".cmd");
            try
            {
                Directory.CreateDirectory(directory);
                await File.WriteAllTextAsync(script, string.Join(Environment.NewLine,
                [
                    "@echo off", "chcp 65001 >nul", ProjectLauncherBuilder.BuildVcEnvironmentCall(environment),
                    "if errorlevel 1 exit /b %errorlevel%", string.Join(" ", arguments), "exit /b %errorlevel%"
                ]), new UTF8Encoding(false), cancellationToken).ConfigureAwait(false);
                progress?.Report($"Building Bifrost x64 {request.Configuration}: {project}");
                await ProcessRunner.RunAsync("cmd.exe", ["/d", "/c", script], projectDirectory, progress, cancellationToken).ConfigureAwait(false);
                if (!File.Exists(libraryPath) || !File.Exists(Path.Combine(directory, "glfw3.dll")))
                    throw new FileNotFoundException($"Bifrost build finished without the required native libraries in '{directory}'.", libraryPath);
                if (ownedBuild) BifrostBuildStamp.Record(libraryPath, fingerprint!);
            }
            finally { if (File.Exists(script)) File.Delete(script); }
        }
        finally { BuildGate.Release(); }
    }

    private static async Task BuildLinuxAsync(ProjectBuildRequest request, string libraryPath,
        IProgress<string>? progress, CancellationToken cancellationToken)
    {
        var projectDirectory = Path.Combine(request.ProjectRoot, "Bifrost");
        if (!File.Exists(Path.Combine(projectDirectory, "CMakeLists.txt")))
            throw new FileNotFoundException("Bifrost/CMakeLists.txt is required to build the Linux runtime.");
        var outputDirectory = Path.GetDirectoryName(libraryPath)!;
        var buildDirectory = Path.Combine(projectDirectory, "obj", "linux-x64", request.Configuration);
        Directory.CreateDirectory(outputDirectory);
        var source = await LinuxNativeToolchain.PathAsync(projectDirectory, request.WslDistribution, cancellationToken);
        var build = await LinuxNativeToolchain.PathAsync(buildDirectory, request.WslDistribution, cancellationToken);
        var output = await LinuxNativeToolchain.PathAsync(outputDirectory, request.WslDistribution, cancellationToken);
        var configureArguments = new List<string>
        {
            "-S", source, "-B", build, $"-DCMAKE_BUILD_TYPE={request.Configuration}", $"-DCMAKE_LIBRARY_OUTPUT_DIRECTORY={output}"
        };
        // Vulkan headers are platform-independent. Reuse the host SDK when compiling through WSL,
        // while FindVulkan still links the Linux loader supplied by the distribution.
        var sdk = Environment.GetEnvironmentVariable("VULKAN_SDK");
        if (OperatingSystem.IsWindows() && !string.IsNullOrWhiteSpace(sdk) && Directory.Exists(Path.Combine(sdk, "Include", "vulkan")))
            configureArguments.Add("-DVulkan_INCLUDE_DIR=" + await LinuxNativeToolchain.PathAsync(Path.Combine(sdk, "Include"), request.WslDistribution, cancellationToken));
        progress?.Report("Building Bifrost linux-x64 with CMake (requires g++, GLFW and Vulkan development packages).");
        await LinuxNativeToolchain.RunAsync("cmake",
            configureArguments,
            projectDirectory, request.WslDistribution, progress, cancellationToken);
        await LinuxNativeToolchain.RunAsync("cmake", ["--build", build, "--parallel", "2"],
            projectDirectory, request.WslDistribution, progress, cancellationToken);
        var builtLibrary = Path.Combine(outputDirectory, "libBifrost.so");
        if (!string.Equals(builtLibrary, libraryPath, StringComparison.Ordinal))
            File.Copy(builtLibrary, libraryPath, overwrite: true);
        if (!File.Exists(libraryPath) || !File.Exists(Path.Combine(outputDirectory, "libglfw.so.3")))
            throw new FileNotFoundException("Bifrost Linux build did not produce libBifrost.so and libglfw.so.3.", libraryPath);
    }

    private static string? FindProject(string projectRoot, string libraryPath)
    {
        var candidate = Path.Combine(Path.GetFullPath(projectRoot), "Bifrost", "Bifrost.vcxproj");
        if (File.Exists(candidate)) return candidate;
        foreach (var start in new[] { Path.GetDirectoryName(libraryPath), Path.GetDirectoryName(typeof(BifrostNativeBuilder).Assembly.Location) })
        for (var directory = start == null ? null : new DirectoryInfo(start); directory != null; directory = directory.Parent)
        {
            foreach (var relative in new[] { "Bifrost.vcxproj", Path.Combine("Bifrost", "Bifrost.vcxproj") })
            {
                candidate = Path.Combine(directory.FullName, relative);
                if (File.Exists(candidate)) return candidate;
            }
        }
        return null;
    }

    private static string? FindVcTargets(string msbuild, string project)
    {
        var toolset = XDocument.Load(project).Descendants().FirstOrDefault(element =>
            element.Name.LocalName == "PlatformToolset" && !element.Value.Contains("$(", StringComparison.Ordinal))?.Value.Trim();
        if (string.IsNullOrEmpty(toolset)) return null;
        for (var root = new DirectoryInfo(Path.GetDirectoryName(msbuild)!); root != null; root = root.Parent)
        {
            var vc = Path.Combine(root.FullName, "MSBuild", "Microsoft", "VC");
            if (!Directory.Exists(vc)) continue;
            return Directory.EnumerateDirectories(vc).OrderByDescending(Path.GetFileName, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault(path => File.Exists(Path.Combine(path, "Platforms", "x64", "PlatformToolsets", toolset, "Toolset.props")));
        }
        return null;
    }
}
