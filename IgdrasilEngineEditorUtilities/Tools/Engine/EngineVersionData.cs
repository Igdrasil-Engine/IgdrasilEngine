using System.IO.Compression;
using System.Text;
using IgdrasilEngine.Engine.Utils;
using Newtonsoft.Json;

namespace IgdrasilEngineEditorUtilities.Tools.Engine;

public class EngineVersionData(string name, string version, string tag = "Release", IReadOnlyList<EngineVersionData.EnginePackageInfo> packages = null)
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

    public class EnginePackageInfo(string name, string description, string path)
    {
        public string Name { get; } = name;
        public string Description { get; } = description;
        public string Path { get; } = path;
    }

    public string Verifier(string path)
    {
        var stream = new MemoryStream();
        foreach (var info in Packages)
        {
            stream.Write(Encoding.UTF8.GetBytes(info.Path));
            stream.Write(File.ReadAllBytes(Path.Join(path, info.Path)));
        }
        return Hash.GenerateSha256(stream);
    }
    public async Task<string> VerifierAsync(string path)
    {
        var stream = new MemoryStream();
        foreach (var info in Packages)
        {
            await stream.WriteAsync(Encoding.UTF8.GetBytes(info.Path));
            await stream.WriteAsync(await File.ReadAllBytesAsync(Path.Join(path, info.Path)));
        }
        return Hash.GenerateSha256(Compression.Compress(stream.ToArray(), CompressionLevel.Optimal));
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