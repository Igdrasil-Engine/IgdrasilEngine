

using System.IO.Compression;
using System.Text;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;
using Newtonsoft.Json;

namespace IgdrasilEngineEditorUtilities.Tools.Engine;

public class EngineVersionData(string name, string version, string tag = "Release", 
    IReadOnlyList<EngineVersionData.EnginePackageInfo> packages = null, 
    IReadOnlyList<EngineVersionData.PackedFile> editorFiles = null)
{
    public EngineVersionData() : this("", "") { }
    
    [JsonProperty(Required = Required.Always)]
    public string Name { get; private set; } = name;
    [JsonProperty(Required = Required.Always)]
    public string Version { get; private set; } = version;
    [JsonProperty(Required = Required.Always)]
    public IReadOnlyList<EnginePackageInfo> Packages { get; private set; } = packages;
    [JsonProperty]
    public string Tag { get; private set; } = tag;
    [JsonProperty]
    public IReadOnlyList<PackedFile> EditorFiles { get; private set; } = editorFiles;

    public class EnginePackageInfo(string name, string description, PackedFile[] files, int mainFileIndex = 0)
    {
        public string Name { get; } = name;
        public string Description { get; } = description;
        public PackedFile[] Files { get; } = files;
        public int MainFileIndex { get; } = mainFileIndex;
    }
    public class PackedFile(string filepath, PackingType type)
    {
        public string Filepath { get; } = filepath;
        public PackingType Type { get; } = type;

        public static byte[] Read(string path, PackingType type)
        {
            return type switch
            {
                PackingType.Raw => File.ReadAllBytes(path),
                PackingType.Deflate => CompressionHelper.DeflateCompress(File.ReadAllBytes(path), CompressionLevel.Optimal),
                PackingType.GZip => CompressionHelper.GZipCompress(File.ReadAllBytes(path), CompressionLevel.Optimal),
                PackingType.Brotli => CompressionHelper.BrotliCompress(File.ReadAllBytes(path), CompressionLevel.Optimal),
                PackingType.ZLib => CompressionHelper.ZLibCompress(File.ReadAllBytes(path), CompressionLevel.Optimal),
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };
        }
        public static async Task<byte[]> ReadAsync(string path, PackingType type)
        {
            return type switch
            {
                PackingType.Raw => await File.ReadAllBytesAsync(path),
                PackingType.Deflate => await CompressionHelper.DeflateCompressAsync(await File.ReadAllBytesAsync(path), CompressionLevel.Optimal),
                PackingType.GZip => await CompressionHelper.GZipCompressAsync(await File.ReadAllBytesAsync(path), CompressionLevel.Optimal),
                PackingType.Brotli => await CompressionHelper.BrotliCompressAsync(await File.ReadAllBytesAsync(path), CompressionLevel.Optimal),
                PackingType.ZLib => await CompressionHelper.ZLibCompressAsync(await File.ReadAllBytesAsync(path), CompressionLevel.Optimal),
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };
        }
        public static void Write(string path, PackingType type, byte[] data)
        {
            switch (type)
            {
                case PackingType.Raw:
                    File.WriteAllBytes(path, data);
                    break;
                case PackingType.Deflate:
                    File.WriteAllBytes(path, CompressionHelper.DeflateDecompress(data));
                    break;
                case PackingType.GZip:
                    File.WriteAllBytes(path, CompressionHelper.GZipDecompress(data));
                    break;
                case PackingType.Brotli:
                    File.WriteAllBytes(path, CompressionHelper.BrotliDecompress(data));
                    break;
                case PackingType.ZLib:
                    File.WriteAllBytes(path, CompressionHelper.ZLibDecompress(data));
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }
        public static async Task WriteAsync(string path, PackingType type, byte[] data)
        {
            switch (type)
            {
                case PackingType.Raw:
                    await File.WriteAllBytesAsync(path, data);
                    break;
                case PackingType.Deflate:
                    await File.WriteAllBytesAsync(path, await CompressionHelper.DeflateDecompressAsync(data));
                    break;
                case PackingType.GZip:
                    await File.WriteAllBytesAsync(path, await CompressionHelper.GZipDecompressAsync(data));
                    break;
                case PackingType.Brotli:
                    await File.WriteAllBytesAsync(path, await CompressionHelper.BrotliDecompressAsync(data));
                    break;
                case PackingType.ZLib:
                    await File.WriteAllBytesAsync(path, await CompressionHelper.ZLibDecompressAsync(data));
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }
    }
    public enum PackingType
    {
        Raw,
        Deflate,
        GZip,
        Brotli,
        ZLib
    }

    public string Verifier(string path)
    {
        var stream = new MemoryStream();
        foreach (var info in Packages)
        {
            foreach (var file in info.Files)
            {
                stream.Write(Encoding.UTF8.GetBytes(file.Filepath));
                stream.Write(File.ReadAllBytes(Path.Join(path, file.Filepath)));
            }
        }
        return HashHelper.GenerateSha256(CompressionHelper.DeflateCompress(stream.ToArray(), CompressionLevel.Optimal));
    }
    public async Task<string> VerifierAsync(string path)
    {
        var stream = new MemoryStream();
        foreach (var info in Packages)
            foreach (var file in info.Files)
            {
                await stream.WriteAsync(Encoding.UTF8.GetBytes(file.Filepath));
                await stream.WriteAsync(await File.ReadAllBytesAsync(Path.Join(path, file.Filepath)));
            }
        
        return HashHelper.GenerateSha256(CompressionHelper.DeflateCompress(stream.ToArray(), CompressionLevel.Optimal));
    }

    protected bool Equals(EngineVersionData other) => Name == other.Name && Version == other.Version;

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        return obj.GetType() == GetType() && Equals((EngineVersionData)obj);
    }

    public override int GetHashCode() => HashCode.Combine(Name, Version);

    public override string ToString() => $"{Version} - {Name}";
}