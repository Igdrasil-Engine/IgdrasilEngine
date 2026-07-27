using System.IO.Compression;
using System.Text;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;

namespace IgdrasilEngine.Editor.Build;

public sealed class AssemblyBundleWriter
{
    public void Write(
        string outputFilePath,
        IReadOnlyList<string> assemblyPaths,
        bool encrypt,
        string? secret,
        CompressionLevel compressionLevel = CompressionLevel.Optimal)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(outputFilePath)
                                  ?? throw new InvalidOperationException("Bundle output directory is missing."));

        using var dataStream = new MemoryStream();
        using (var writer = new BinaryWriter(dataStream, Encoding.UTF8, leaveOpen: true))
        {
            writer.Write(assemblyPaths.Count);
            foreach (var assemblyPath in assemblyPaths)
                new PackedAssembly(assemblyPath).Save(writer);
            writer.Flush();
        }

        dataStream.Position = 0;
        using var compressed = CompressionHelper.Compress(dataStream, compressionLevel, CompressionMethod.Brotli);
        using var stream = File.Open(outputFilePath, FileMode.Create, FileAccess.Write, FileShare.None);

        if (encrypt)
        {
            if (string.IsNullOrWhiteSpace(secret))
                throw new InvalidOperationException("Bundle secret must be provided when encryption is enabled.");

            using var encrypted = EncryptionHelper.AesEncrypt(
                compressed,
                EncryptionHelper.AesCreateKey(secret),
                EncryptionHelper.AesCreateIV(secret));
            encrypted.Position = 0;
            encrypted.CopyTo(stream);
            return;
        }

        compressed.Position = 0;
        compressed.CopyTo(stream);
    }
}
