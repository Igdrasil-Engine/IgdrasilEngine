using System.IO.Compression;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;
using IgdrasilEngine.Engine.Utils.Trees;
using SharpFont;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Editor.Tools;

public static class AssetManager
{
    public static string AssetDir = Directory.GetCurrentDirectory();
    
    internal static readonly Tree<string, Asset> Assets = new(
        path => path.Split(Path.DirectorySeparatorChar),
        frags => string.Join(Path.DirectorySeparatorChar, frags)
    );
    
    public static void UpdateAssetRegistry(Func<IEnumerable<string>, int> conflictResolver)
    {
        List<string> conflictFiles = [];
        
        var files = Directory.GetFiles(AssetDir, "*", SearchOption.AllDirectories);
        foreach (var file in files)
        {
            var rel = ToAssetPath(file);
            string hash;
            using(var stream = File.OpenRead(file))
                hash = HashHelper.GenerateSha256(stream);
            
            if (Assets.TryGetValue(rel, out var value))
                value.Hash = hash;
            else
            {
                conflictFiles.Clear();
                foreach (var (key, (_, h, _)) in Assets)
                    if (hash == h && !files.Contains(FromAssetPath(key)))
                        conflictFiles.Add(key);

                if (conflictFiles.Count > 0)
                {
                    var key = conflictFiles.Count > 1 ? conflictFiles[conflictResolver.Invoke(conflictFiles)] : conflictFiles[0];
                    Assets[rel] = new Asset(Assets[key].Guid, hash, Assets[key].Properties);
                    Assets.Remove(key);
                }
                else 
                    Assets.Add(rel, new Asset(Guid.NewGuid(), hash, GenerateProperties(file)));
            }
        }
        
        Assets.Remove(path => !Path.Exists(FromAssetPath(path)));
    }

    public static string ToAssetPath(string path) => Path.GetRelativePath(AssetDir, path);

    public static string FromAssetPath(string path) => Path.GetFullPath(path, AssetDir);

    public static YamlMappingNode? GetProperties(string path) => Assets[path]?.Properties;

    public static Guid? GetGuid(string path) => Assets[path]?.Guid;

    public static void ChangeGuid(string path, Guid guid)
    {
        if (Assets[path] == null) return;
        Assets[path].Guid = guid;
    }
    public static void Move(string from, string to)
    {
        Assets[to] = Assets[from];
        Assets.Remove(from);
        File.Move(from, to);
    }
    public static void Delete(string file)
    {
        Assets.Remove(file);
        File.Delete(file);
    }
    public static void Add(string path, Guid guid)
    {
        string hash;
        using(var stream = File.OpenRead(path))
            hash = HashHelper.GenerateSha256(stream);
        Assets.Add(ToAssetPath(path), new Asset(guid, hash, GenerateProperties(path)));
    }
        

    public static void SaveAssetRegistry(string path)
    {
        var node = new YamlMappingNode();
        
        foreach (var (key, (guid, hash, data)) in Assets)
            node.Add(key, new YamlMappingNode
            {
                { "Guid", guid.ToString() },
                { "Hash", hash },
                { "Data", data }
            });
        
        
        using var writer = new StreamWriter(path);
        new YamlStream { new YamlDocument(node) }.Save(writer, false);
    }
    public static void LoadAssetRegistry(string path)
    {
        var stream = new YamlStream();
        using(var reader = new StreamReader(path))
            stream.Load(reader);
        
        foreach (var document in stream.Documents)
        {
            if (document.RootNode is not YamlMappingNode assets) continue;
            foreach (var (key, value) in assets)
            {
                if (key is not YamlScalarNode assetPath || assetPath.Value == null) continue;
                if (value is not YamlMappingNode assetData) continue;
                if (assetData["Guid"] is not YamlScalarNode guidNode 
                    || !Guid.TryParse(guidNode.Value, out var guid)) continue;
                if (assetData["Hash"] is not YamlScalarNode hashNode 
                    || hashNode.Value == null) continue;
                if (assetData["Data"] is not YamlMappingNode data) continue;
                
                Assets[assetPath.Value] = new Asset(guid, hashNode.Value, data);
            }
        }
    }
    
    public static IReadOnlyTree<string, Asset> GetAssets() => Assets;
    
    private static YamlMappingNode GenerateProperties(string path)
    {
        var properties = new YamlMappingNode();
        var extension = Path.GetExtension(path);
        switch (extension)
        {
            // Containers
            case ".scene": {
                properties.Add("Content", "Scene"); 
                SetContainerProperties(path, properties);
                break;
            }
            case ".lang": {
                properties.Add("Content", "Localization"); 
                SetContainerProperties(path, properties);
                break;
            }
            case ".asset": {
                SetContainerProperties(path, properties);
                break;
            }
            
            // Shaders
            case ".shader":
                properties.Add("Type", "Shader");
                break;
            case ".csh":
                properties.Add("Type", "Compiled Shader");
                break;
            
            // Image
            case ".nic":
            case ".png":
            case ".jpg":
            case ".jpeg":
            case ".bmp":
            case ".tga":
            case ".hdr": {
                properties.Add("Type", "Image");
                properties.Add("Codec", extension.Equals(".jpg", 
                    StringComparison.InvariantCultureIgnoreCase) 
                    ? "JPEG" : extension[1..].ToUpper());
                break;
            }
            
            // Code
            case ".cs":
                properties.Add("Type", "Code");
                break;
            
            // Font
            case ".ttf":
                properties.Add("Type", "Font");
                properties.Add("Render", LoadTarget.Normal.ToString());
                properties.Add("Size", "26.6");
                break;
            
            // Text
            case ".txt":
                properties.Add("Type", "Text");
                break;
            
            // Container Or Text
            case ".xml":
                if (Path.GetExtension(path[..^4]) == ".shader")
                    properties.Add("Type", "Shader");
                else 
                    try {
                        SetContainerProperties(path, properties);
                    } catch {
                        properties.Add("Type", "Text");
                    }
                break;
            case ".json":
            case ".yaml":
                try {
                    SetContainerProperties(path, properties);
                } catch {
                    properties.Add("Type", "Text");
                }
                break;
                
            
            // Container Or Binary
            default:
                try {
                    SetContainerProperties(path, properties);
                } catch {
                    properties.Add("Type", "Binary");
                }
                break;
        }
        return properties;
    }

    private static void SetContainerProperties(string path, YamlMappingNode properties)
    {
        var serializer = ComputeSerializerType(path);
        properties.Add("Type", "Container");
        if (serializer.StartsWith("Compressed"))
        {
            properties.Add("CompressionLevel", CompressionLevel.Optimal.ToString());
            properties.Add("CompressionMethod", serializer.Replace("Compressed ", ""));
            serializer = "Binary";
        }
        properties.Add("Serializer", serializer);
    }

    private static Dictionary<IAssetBundleSerializer, string> Serializers { get; } = new(){
        {new AssetBundleBinarySerializer(), "Binary"},
        {new AssetBundleCompressedSerializer(CompressionLevel.Optimal), "Compressed Deflate"},
        {new AssetBundleCompressedSerializer(CompressionLevel.Optimal, CompressionMethod.GZip), "Compressed GZip"},
        {new AssetBundleCompressedSerializer(CompressionLevel.Optimal, CompressionMethod.Brotli), "Compressed Brotli"},
        {new AssetBundleCompressedSerializer(CompressionLevel.Optimal, CompressionMethod.ZLib), "Compressed ZLib"},
        {new AssetBundleCompressedSerializer(CompressionLevel.Optimal, CompressionMethod.LZMA), "Compressed LZMA"},
        {new AssetBundleJsonSerializer(), "Json"},
        {new AssetBundlePropertySerializer(), "Property"},
        {new AssetBundleXmlSerializer(), "Xml"},
        {new AssetBundleYamlSerializer(), "Yaml"}
    };
    private static string ComputeSerializerType(string path)
    {
        var data = File.ReadAllBytes(path);
        foreach (var (serializer, type) in Serializers)
            try {
                serializer.Deserialize(data);
                return type;
            } catch { }
        
        throw new NotSupportedException("Could not find serializer type for " + path);
    }
    public static (AssetBundle? bundle, string type) Deserialize(string path)
    {
        var data = File.ReadAllBytes(path);
        foreach (var (serializer, type) in Serializers)
            try {
                return (serializer.Deserialize(data), type);
            } catch { }
        throw new NotSupportedException("Could not find serializer type for " + path);
    }

    public class Asset
    {
        public Guid Guid;
        public string Hash;
        public YamlMappingNode Properties;

        public Asset(Guid guid, string hash, YamlMappingNode properties)
        {
            Guid = guid;
            Hash = hash;
            Properties = properties;
        }

        public void Deconstruct(out Guid guid, out string hash, out YamlMappingNode properties)
        {
            guid = Guid;
            hash = Hash;
            properties = Properties;
        }

        protected bool Equals(Asset other)
        {
            return Guid.Equals(other.Guid) && Hash == other.Hash && Properties.Equals(other.Properties);
        }

        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((Asset)obj);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Guid, Hash, Properties);
        }
    }
}