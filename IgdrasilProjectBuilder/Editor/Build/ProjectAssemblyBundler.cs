using System.IO.Compression;
using System.Text;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;

namespace IgdrasilEngine.Editor.Build;

public sealed class ProjectAssemblyBundler
{
    public AssemblyBundleResult Bundle(AssemblyBundleRequest request)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(request.OutputFilePath)
                                  ?? throw new InvalidOperationException("Bundle output directory is missing."));

        var excluded = request.ExcludedAssemblyNames
            .Select(NormalizeAssemblyName)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var assemblyPaths = Directory.GetFiles(request.InputDirectory, "*.dll", SearchOption.TopDirectoryOnly)
            .Where(path => !excluded.Contains(NormalizeAssemblyName(path)))
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        using var dataStream = new MemoryStream();
        using (var writer = new BinaryWriter(dataStream, Encoding.UTF8, leaveOpen: true))
        {
            writer.Write(assemblyPaths.Length);
            foreach (var assemblyPath in assemblyPaths)
                new PackedAssembly(assemblyPath).Save(writer);
            writer.Flush();
        }

        var payload = CompressionHelper.Compress(dataStream.ToArray(), CompressionLevel.Optimal, CompressionMethod.Brotli);
        var outputBytes = request.Encrypt
            ? EncryptPayload(payload, request.Secret)
            : payload;

        File.WriteAllBytes(request.OutputFilePath, outputBytes);

        return new AssemblyBundleResult
        {
            OutputFilePath = request.OutputFilePath,
            BundledAssemblies = assemblyPaths.Select(Path.GetFullPath).ToArray()
        };
    }

    private static byte[] EncryptPayload(byte[] payload, string? secret)
    {
        if (string.IsNullOrWhiteSpace(secret))
            throw new InvalidOperationException("Bundle secret must be provided when encryption is enabled.");

        return EncryptionHelper.AesEncrypt(
            payload,
            EncryptionHelper.AesCreateKey(secret),
            EncryptionHelper.AesCreateIV(secret));
    }

    private static string NormalizeAssemblyName(string pathOrName)
    {
        var fileName = Path.GetFileName(pathOrName);
        return Path.GetFileNameWithoutExtension(fileName);
    }
}
