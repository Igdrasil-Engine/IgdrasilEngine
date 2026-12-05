using System.Security;
using System.Security.Cryptography;

namespace IgdrasilEngine.Engine.Runtime.GPU;

internal sealed class ProgramBinaryCache(string? directory, long maxBytes)
{
    private const string Extension = ".igclbin";
    internal bool IsEnabled => directory != null;
    private static ReadOnlySpan<byte> Magic => "IGCLBIN2"u8;

    internal byte[]? Read(string key)
    {
        if (directory == null) return null;
        try
        {
            using var file = File.OpenRead(Path.Combine(directory, key + Extension));
            if (file.Length <= 40 || file.Length > maxBytes || file.Length > int.MaxValue) return null;
            Span<byte> header = stackalloc byte[40];
            file.ReadExactly(header);
            if (!header[..8].SequenceEqual(Magic)) return null;
            var payload = new byte[checked((int)file.Length - 40)];
            file.ReadExactly(payload);
            if (!CryptographicOperations.FixedTimeEquals(SHA256.HashData(payload), header[8..])) return null;
            try { File.SetLastWriteTimeUtc(file.Name, DateTime.UtcNow); }
            catch (Exception ex) when (IsStorageError(ex)) { }
            return payload;
        }
        catch (Exception ex) when (IsStorageError(ex)) { return null; }
    }

    internal void Write(string key, byte[] payload)
    {
        if (directory == null || payload.LongLength + 40 > maxBytes) return;
        string? temporary = null;
        try
        {
            Directory.CreateDirectory(directory);
            var target = Path.Combine(directory, key + Extension);
            temporary = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
            using (var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                file.Write(Magic);
                file.Write(SHA256.HashData(payload));
                file.Write(payload);
                file.Flush(true);
            }
            File.Move(temporary, target, true);
            temporary = null;
            Prune();
        }
        catch (Exception ex) when (IsStorageError(ex)) { }
        finally
        {
            if (temporary != null)
                try { File.Delete(temporary); }
                catch (Exception ex) when (IsStorageError(ex)) { }
        }
    }

    private void Prune()
    {
        var entries = new DirectoryInfo(directory!).GetFiles("*" + Extension)
            .Where(f => Path.GetFileNameWithoutExtension(f.Name).Length == 64 &&
                Path.GetFileNameWithoutExtension(f.Name).All(Uri.IsHexDigit))
            .OrderBy(f => f.LastWriteTimeUtc).ToArray();
        var total = entries.Sum(f => f.Length);
        foreach (var entry in entries)
        {
            if (total <= maxBytes) break;
            var length = entry.Length;
            entry.Delete();
            total -= length;
        }
    }

    private static bool IsStorageError(Exception ex) => ex is IOException or UnauthorizedAccessException or SecurityException;
}
