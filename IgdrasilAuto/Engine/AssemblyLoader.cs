using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;

namespace IgdrasilEngine.Engine;

public static class AssemblyLoader
{
    public static void LoadAssemblies(string filepath, string secret)
    {
        using var stream = File.Open(filepath, FileMode.Open,  FileAccess.Read, FileShare.Read);
        using var decrypted = EncryptionHelper.AesDecrypt(
            stream, 
            EncryptionHelper.AesCreateKey(secret), 
            EncryptionHelper.AesCreateIV(secret)
        );
        decrypted.Position = 0;
        using var dataStream = CompressionHelper.Decompress(decrypted, CompressionMethod.Brotli);
        using var reader = new BinaryReader(dataStream);
        var assemblyCount = reader.ReadInt32();
        for (var i = 0; i < assemblyCount; i++)
        {
            var size = reader.ReadInt32();
            new PackedAssembly(reader.ReadBytes(size)).Load();
        }
    }
}
