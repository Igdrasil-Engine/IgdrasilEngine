using System.Text.Json;

namespace IgdrasilEngine.Editor.Build;

internal static class PoclPackageCache
{
    internal const string Version = "7.2";
    private static readonly SemaphoreSlim Gate = new(1, 1);

    internal static async Task<string> GetAsync(ProjectBuildRequest request, string runtime,
        IProgress<string>? progress, CancellationToken cancellationToken)
    {
        var cache = Path.Combine(request.ProjectRoot, "artifacts", ".tool-cache", "pocl", Version);
        var source = Path.Combine(cache, runtime);
        var marker = Path.Combine(source, ".complete");
        var revision = runtime == "win-x64" ? "pocl7.2-icd2026.05.29-app-local-r3" : "pocl7.2-llvm19-icd2026.05.29-r1";
        await Gate.WaitAsync(cancellationToken);
        try
        {
            if (File.Exists(marker) && await File.ReadAllTextAsync(marker, cancellationToken) == revision)
            {
                await PrepareLinuxToolsAsync();
                return source;
            }
            Directory.CreateDirectory(source);
            progress?.Report($"Preparing private PoCL {Version} and dependencies for {runtime}...");
            if (runtime == "win-x64")
            {
                if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("Packaging Windows PoCL requires Windows.");
                var archive = await VerifiedToolDownload.GetAsync(
                    "https://github.com/pocl/pocl/releases/download/v7.2/PoCL-7.2.0-win64.exe",
                    Path.Combine(cache, "PoCL-7.2.0-win64.exe"), "474e4321728c022132b872ea7b4c1158756f3344ffd703adb8b0f9b5cde37593", cancellationToken);
                var sevenZip = new[] { Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "7-Zip", "7z.exe"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "7-Zip", "7z.exe") }.FirstOrDefault(File.Exists) ?? "7z";
                await ProcessRunner.RunAsync(sevenZip, ["x", archive, "-o" + source, "-y", "bin/*", "share/*"],
                    request.ProjectRoot, progress, cancellationToken);
                Directory.CreateDirectory(Path.Combine(source, "licenses", "PoCL"));
                await VerifiedToolDownload.GetAsync("https://raw.githubusercontent.com/pocl/pocl/v7.2/COPYING",
                    Path.Combine(source, "licenses", "PoCL", "COPYING"), "45fb93fabdc1d189c427931d14c1b07b66787e12bf3c582a8931164b41f654ef", cancellationToken);
            }
            else
            {
                var tool = await VerifiedToolDownload.GetAsync(
                    "https://github.com/mamba-org/micromamba-releases/releases/download/2.10.0-0/micromamba-linux-64",
                    Path.Combine(cache, "micromamba-linux-64"), "701f39c06f8e6a670a0e186c8479b9e5c0502a2f0cda6cef65d83bdd2875e8bd", cancellationToken);
                var linuxTool = await LinuxNativeToolchain.PathAsync(tool, request.WslDistribution, cancellationToken);
                var linuxSource = await LinuxNativeToolchain.PathAsync(source, request.WslDistribution, cancellationToken);
                var root = Path.Combine(cache, "mamba-root");
                var linuxRoot = await LinuxNativeToolchain.PathAsync(root, request.WslDistribution, cancellationToken);
                var lockFile = Path.Combine(cache, "pocl-linux-64.lock");
                await using (var resource = typeof(PoclPackageCache).Assembly.GetManifestResourceStream("Igdrasil.PoclLinuxLock")
                    ?? throw new InvalidOperationException("The PoCL dependency lock is missing."))
                await using (var output = File.Create(lockFile)) await resource.CopyToAsync(output, cancellationToken);
                var linuxLock = await LinuxNativeToolchain.PathAsync(lockFile, request.WslDistribution, cancellationToken);
                await LinuxNativeToolchain.RunAsync("chmod", ["+x", linuxTool], request.ProjectRoot, request.WslDistribution, progress, cancellationToken);
                await LinuxNativeToolchain.RunAsync(linuxTool, ["create", "--no-rc", "--no-env", "-y", "--always-copy",
                    "--root-prefix", linuxRoot, "--prefix", linuxSource, "--file", linuxLock],
                    request.ProjectRoot, request.WslDistribution, progress, cancellationToken);
                foreach (var metadata in Directory.GetFiles(Path.Combine(source, "conda-meta"), "*.json"))
                {
                    using var document = JsonDocument.Parse(await File.ReadAllTextAsync(metadata, cancellationToken));
                    var packageSource = document.RootElement.GetProperty("link").GetProperty("source").GetString()!;
                    if (!packageSource.StartsWith(linuxRoot + "/", StringComparison.Ordinal))
                        throw new InvalidDataException("PoCL package metadata points outside its private package cache.");
                    var licenses = Path.Combine(root, packageSource[(linuxRoot.Length + 1)..].Replace('/', Path.DirectorySeparatorChar), "info", "licenses");
                    if (Directory.Exists(licenses)) PoclRuntimeDeployment.CopyTree(licenses,
                        Path.Combine(source, "licenses", Path.GetFileNameWithoutExtension(metadata)), cancellationToken);
                }
            }
            await OpenClLoaderBuilder.BuildAsync(request, runtime,
                Path.Combine(source, runtime == "win-x64" ? "bin" : "lib", runtime == "win-x64" ? "IgdrasilOpenCL.dll" : "libOpenCL.so.1"), progress, cancellationToken);
            if (runtime == "win-x64") File.Delete(Path.Combine(source, "bin", "OpenCL.dll"));
            await PrepareLinuxToolsAsync();
            await File.WriteAllTextAsync(marker, revision, cancellationToken);
            return source;
        }
        finally { Gate.Release(); }

        async Task PrepareLinuxToolsAsync()
        {
            if (runtime != "linux-x64") return;
            // Clang packages can contain optional OpenMP header aliases without an OpenMP installation.
            // No valid files are removed; required OpenCL tools and libraries are validated before deployment.
            var linuxSource = await LinuxNativeToolchain.PathAsync(source, request.WslDistribution, cancellationToken);
            await LinuxNativeToolchain.RunAsync("find", ["-L", linuxSource, "-type", "l", "-delete"],
                request.ProjectRoot, request.WslDistribution, progress, cancellationToken);
            // Clang's Linux driver invokes 'ld'. Supply LLD under that name so no system binutils is required.
            await LinuxNativeToolchain.RunAsync("cp", ["--remove-destination", linuxSource + "/bin/ld.lld", linuxSource + "/bin/ld"],
                request.ProjectRoot, request.WslDistribution, progress, cancellationToken);
        }
    }
}
