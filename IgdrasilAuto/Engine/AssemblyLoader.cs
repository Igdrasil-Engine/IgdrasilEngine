using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.Utils.Compression;

namespace IgdrasilEngine.Engine;

public static class AssemblyLoader
{
    public static void LoadAssemblies(string filepath)
    {
        using var stream = File.Open(filepath, FileMode.Open,  FileAccess.Read, FileShare.Read);
        using var dataStream = CompressionHelper.Decompress(stream, CompressionMethod.Brotli);
        using var reader = new BinaryReader(dataStream);
        var assemblyCount = reader.ReadInt32();
        for (var i = 0; i < assemblyCount; i++)
        {
            var size = reader.ReadInt32();
            new PackedAssembly(reader.ReadBytes(size)).Load();
        }
    }
}