using System.Security.Cryptography;

namespace IgdrasilEngine.Editor.Build;

internal static class VerifiedToolDownload
{
    private static readonly HttpClient Client = new() { Timeout = TimeSpan.FromMinutes(15) };

    internal static async Task<string> GetAsync(string url, string path, string sha256, CancellationToken cancellationToken)
    {
        if (File.Exists(path) && await HashAsync(path, cancellationToken) == sha256) return path;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temporary = path + ".download";
        using var response = await Client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();
        await using (var stream = File.Create(temporary))
            await response.Content.CopyToAsync(stream, cancellationToken);
        if (await HashAsync(temporary, cancellationToken) != sha256)
            throw new InvalidDataException($"SHA-256 mismatch for '{url}'.");
        File.Move(temporary, path, overwrite: true);
        return path;
    }

    private static async Task<string> HashAsync(string path, CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        return Convert.ToHexString(await SHA256.HashDataAsync(stream, cancellationToken)).ToLowerInvariant();
    }
}
