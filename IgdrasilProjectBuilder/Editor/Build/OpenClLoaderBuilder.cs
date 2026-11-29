using System.IO.Compression;
using System.Text;

namespace IgdrasilEngine.Editor.Build;

internal static class OpenClLoaderBuilder
{
    internal const string Version = "2026.05.29";

    internal static async Task BuildAsync(ProjectBuildRequest request, string runtime, string destination,
        IProgress<string>? progress, CancellationToken cancellationToken)
    {
        var cache = Path.Combine(request.ProjectRoot, "artifacts", ".tool-cache", "opencl-loader", Version);
        var loader = await SourceAsync("OpenCL-ICD-Loader", "e95dba2093149c3e8c614fc24c0eccd823d1b9cd17d5b2a41498d10594107f8f");
        var headers = await SourceAsync("OpenCL-Headers", "0bdef6f653c577827a75fac3e3f18b0bf000171e39fa65c2eb84ec804c822cab");
        var build = Path.Combine(cache, "build-" + runtime);
        Directory.CreateDirectory(build);
        string binary;
        if (runtime == "linux-x64")
        {
            var sourcePath = await LinuxNativeToolchain.PathAsync(loader, request.WslDistribution, cancellationToken);
            var headerPath = await LinuxNativeToolchain.PathAsync(headers, request.WslDistribution, cancellationToken);
            var buildPath = await LinuxNativeToolchain.PathAsync(build, request.WslDistribution, cancellationToken);
            await LinuxNativeToolchain.RunAsync("cmake", ["-S", sourcePath, "-B", buildPath,
                "-DCMAKE_BUILD_TYPE=Release", "-DBUILD_TESTING=OFF", "-DENABLE_OPENCL_LAYERS=OFF",
                "-DOPENCL_ICD_LOADER_HEADERS_DIR=" + headerPath], request.ProjectRoot, request.WslDistribution, progress, cancellationToken);
            await LinuxNativeToolchain.RunAsync("cmake", ["--build", buildPath, "--config", "Release", "-j", "2"],
                request.ProjectRoot, request.WslDistribution, progress, cancellationToken);
            binary = Path.Combine(build, "libOpenCL.so.1.0.0");
        }
        else
        {
            // Wine and elevated Windows processes may ignore ICD environment variables.
            // Discover only the fixed driver adjacent to this private loader, preserving upstream's secure getenv checks.
            var windowsSource = Path.Combine(loader, "loader", "windows", "icd_windows.c");
            var windowsCode = await File.ReadAllTextAsync(windowsSource, cancellationToken);
            if (!windowsCode.Contains("IGDRASIL_APP_LOCAL_POCL", StringComparison.Ordinal))
            {
                const string insertionPoint = "    khrIcdVendorsEnumerateEnv();";
                if (!windowsCode.Contains(insertionPoint, StringComparison.Ordinal))
                    throw new InvalidDataException("The pinned ICD loader's Windows discovery entry point changed.");
                windowsCode = windowsCode.Replace(insertionPoint, """
                    /* IGDRASIL_APP_LOCAL_POCL: the adjacent private CPU driver requires no registry entry. */
                    HMODULE igdrasilModule = NULL;
                    char igdrasilDriver[MAX_PATH];
                    if (GetModuleHandleExA(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS | GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT,
                        (LPCSTR)&khrIcdOsVendorsEnumerate, &igdrasilModule))
                    {
                        DWORD length = GetModuleFileNameA(igdrasilModule, igdrasilDriver, MAX_PATH);
                        if (length > 0 && length < MAX_PATH)
                        {
                            char* separator = strrchr(igdrasilDriver, '\\');
                            if (separator && (size_t)(separator - igdrasilDriver) + sizeof("\\pocl.dll") <= MAX_PATH)
                            {
                                strcpy(separator + 1, "pocl.dll");
                                if (GetFileAttributesA(igdrasilDriver) != INVALID_FILE_ATTRIBUTES)
                                    khrIcdVendorAdd(igdrasilDriver);
                            }
                        }
                    }
                    khrIcdVendorsEnumerateEnv();
                    """, StringComparison.Ordinal);
                await File.WriteAllTextAsync(windowsSource, windowsCode, cancellationToken);
            }
            var msbuild = ProjectLauncherBuilder.FindMsBuildPath()
                ?? throw new InvalidOperationException("Building the OpenCL loader requires Visual C++ Build Tools.");
            var environment = ProjectLauncherBuilder.FindVcEnvironmentScriptPath(msbuild)
                ?? throw new InvalidOperationException("The Visual C++ environment script was not found.");
            string? cmake = null;
            for (var root = new DirectoryInfo(Path.GetDirectoryName(msbuild)!); root is not null; root = root.Parent)
            {
                var candidate = Path.Combine(root.FullName, "Common7", "IDE", "CommonExtensions", "Microsoft", "CMake", "CMake", "bin", "cmake.exe");
                if (File.Exists(candidate)) { cmake = candidate; break; }
            }
            cmake ??= "cmake";
            var script = Path.Combine(build, "build-loader.cmd");
            static string Q(string value) => ProjectLauncherBuilder.QuoteForCmd(value);
            await File.WriteAllTextAsync(script, string.Join(Environment.NewLine,
                "@echo off", ProjectLauncherBuilder.BuildVcEnvironmentCall(environment),
                "if errorlevel 1 exit /b %errorlevel%",
                $"{Q(cmake)} -S {Q(loader)} -B {Q(build)} -G \"NMake Makefiles\" -DCMAKE_BUILD_TYPE=Release -DBUILD_TESTING=OFF -DENABLE_OPENCL_LAYERS=OFF -DOPENCL_ICD_LOADER_HEADERS_DIR={Q(headers)}",
                "if errorlevel 1 exit /b %errorlevel%", $"{Q(cmake)} --build {Q(build)} --config Release",
                "exit /b %errorlevel%"), Encoding.ASCII, cancellationToken);
            await ProcessRunner.RunAsync("cmd.exe", ["/c", script], request.ProjectRoot, progress, cancellationToken);
            binary = Path.Combine(build, "OpenCL.dll");
        }
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        if (runtime == "linux-x64")
            await LinuxNativeToolchain.RunAsync("cp", ["--remove-destination",
                await LinuxNativeToolchain.PathAsync(binary, request.WslDistribution, cancellationToken),
                await LinuxNativeToolchain.PathAsync(destination, request.WslDistribution, cancellationToken)],
                request.ProjectRoot, request.WslDistribution, progress, cancellationToken);
        else File.Copy(binary, destination, overwrite: true);
        var notices = Path.Combine(Path.GetDirectoryName(destination)!, "..", "licenses", "OpenCL-ICD-Loader");
        Directory.CreateDirectory(notices);
        foreach (var file in Directory.GetFiles(loader, "LICENSE*"))
            File.Copy(file, Path.Combine(notices, Path.GetFileName(file)), overwrite: true);

        async Task<string> SourceAsync(string repository, string digest)
        {
            var archive = await VerifiedToolDownload.GetAsync(
                $"https://codeload.github.com/KhronosGroup/{repository}/zip/refs/tags/v{Version}",
                Path.Combine(cache, repository + ".zip"), digest, cancellationToken);
            var source = Path.Combine(cache, repository + "-" + Version);
            if (!Directory.Exists(source)) ZipFile.ExtractToDirectory(archive, cache);
            return source;
        }
    }
}
