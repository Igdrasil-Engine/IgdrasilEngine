using System.IO.Compression;
using System.Security.Cryptography;

namespace IgdrasilEngine.Editor.Build;

internal static class SlangPackageCache
{
    internal const string Version = "2026.23";
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static readonly HttpClient Client = new() { Timeout = TimeSpan.FromMinutes(10) };

    public static async Task<string> GetAsync(ProjectBuildRequest request, string runtimeIdentifier,
        IProgress<string>? progress, CancellationToken cancellationToken)
    {
        BuildTarget.Validate(runtimeIdentifier);
        var linux = runtimeIdentifier == "linux-x64";
        var asset = linux ? $"slang-{Version}-linux-x86_64-glibc-2.27.zip" : $"slang-{Version}-windows-x86_64.zip";
        var digest = linux
            ? "21235a8cf1af61b530a0829d16469f3bce29c4bb2014b1594b2e4d50c0187756"
            : "9fce5e31cc458a6e5752843c7b32f2f3c523efffdc65fad2031208fc0495c8b2";
        var cache = Path.Combine(request.ProjectRoot, "artifacts", ".tool-cache", "slang", Version);
        var directory = Path.Combine(cache, runtimeIdentifier);
        var marker = Path.Combine(directory, ".complete");
        await Gate.WaitAsync(cancellationToken);
        try
        {
            if (File.Exists(marker) && (await File.ReadAllTextAsync(marker, cancellationToken)).Trim() == digest)
                return directory;
            Directory.CreateDirectory(cache);
            var archive = Path.Combine(cache, asset);
            if (!File.Exists(archive) || await HashAsync(archive, cancellationToken) != digest)
            {
                progress?.Report($"Downloading official Slang {Version} for {runtimeIdentifier}...");
                var download = archive + ".download";
                using var response = await Client.GetAsync(
                    $"https://github.com/shader-slang/slang/releases/download/v{Version}/{asset}",
                    HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                response.EnsureSuccessStatusCode();
                await using (var output = File.Create(download))
                    await response.Content.CopyToAsync(output, cancellationToken);
                if (await HashAsync(download, cancellationToken) != digest)
                    throw new InvalidDataException($"SHA-256 mismatch for the official Slang package '{asset}'.");
                File.Move(download, archive, overwrite: true);
            }
            Directory.CreateDirectory(directory);
            ExtractZip(archive, directory, cancellationToken);
            await File.WriteAllTextAsync(marker, digest, cancellationToken);
            return directory;
        }
        finally { Gate.Release(); }
    }

    private static async Task<string> HashAsync(string path, CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        return Convert.ToHexString(await SHA256.HashDataAsync(stream, cancellationToken)).ToLowerInvariant();
    }

    // Linux release ZIPs contain .so symlinks. Materialize their targets so the cache
    // and copied distribution also work on Windows without symlink privileges.
    internal static void ExtractZip(string archivePath, string directory, CancellationToken cancellationToken = default)
    {
        var root = Path.GetFullPath(directory);
        var links = new Dictionary<string, string>();
        using var archive = ZipFile.OpenRead(archivePath);
        foreach (var entry in archive.Entries)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var destination = CheckedPath(root, Path.Combine(root, entry.FullName.Replace('\\', '/')));
            if (entry.FullName.EndsWith('/') || entry.FullName.EndsWith('\\'))
            {
                Directory.CreateDirectory(destination);
                continue;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            if (((entry.ExternalAttributes >> 16) & 0xF000) == 0xA000)
            {
                using var reader = new StreamReader(entry.Open());
                links.Add(destination, CheckedPath(root, Path.Combine(Path.GetDirectoryName(destination)!, reader.ReadToEnd())));
                continue;
            }
            entry.ExtractToFile(destination, overwrite: true);
        }
        while (links.Count > 0)
        {
            var resolved = false;
            foreach (var (destination, target) in links.ToArray())
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (links.ContainsKey(target) || !File.Exists(target)) continue;
                File.Copy(target, destination, overwrite: true);
                links.Remove(destination);
                resolved = true;
            }
            if (!resolved) throw new InvalidDataException("The Slang ZIP contains unresolved or cyclic symbolic links.");
        }
    }

    private static string CheckedPath(string root, string path)
    {
        var fullPath = Path.GetFullPath(path);
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (!fullPath.StartsWith(root + Path.DirectorySeparatorChar, comparison))
            throw new InvalidDataException("A Slang archive entry escapes its destination directory.");
        return fullPath;
    }
}
