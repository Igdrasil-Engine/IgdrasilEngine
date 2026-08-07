using System.IO.Compression;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;
using IgdrasilEngine.Engine.Utils.Trees;
using SharpFont;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Editor.Tools;

public sealed class AssetIndex
{
    private static readonly Dictionary<IAssetBundleSerializer, string> Serializers = new()
    {
        { new AssetBundleBinarySerializer(), "Binary" },
        { new AssetBundleCompressedSerializer(CompressionLevel.Optimal), "Compressed Deflate" },
        { new AssetBundleCompressedSerializer(CompressionLevel.Optimal, CompressionMethod.GZip), "Compressed GZip" },
        { new AssetBundleCompressedSerializer(CompressionLevel.Optimal, CompressionMethod.Brotli), "Compressed Brotli" },
        { new AssetBundleCompressedSerializer(CompressionLevel.Optimal, CompressionMethod.ZLib), "Compressed ZLib" },
        { new AssetBundleCompressedSerializer(CompressionLevel.Optimal, CompressionMethod.LZMA), "Compressed LZMA" },
        { new AssetBundleJsonSerializer(), "Json" },
        { new AssetBundlePropertySerializer(), "Property" },
        { new AssetBundleXmlSerializer(), "Xml" },
        { new AssetBundleYamlSerializer(), "Yaml" }
    };

    public AssetIndex(string assetDirectory)
    {
        AssetDirectory = Path.GetFullPath(assetDirectory);
        Assets = new Tree<string, AssetManager.Asset>(
            path => path.Split(Path.DirectorySeparatorChar),
            fragments => string.Join(Path.DirectorySeparatorChar, fragments));
    }

    public string AssetDirectory { get; }
    public Tree<string, AssetManager.Asset> Assets { get; }

    public void Synchronize(Func<IEnumerable<string>, int> conflictResolver)
    {
        var conflictFiles = new List<string>();
        var files = Directory.GetFiles(AssetDirectory, "*", SearchOption.AllDirectories);
        var fileSet = files.ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var file in files)
        {
            var relativePath = ToAssetPath(file);
            string hash;
            using (var stream = File.OpenRead(file))
                hash = HashHelper.GenerateSha256(stream);

            if (Assets.TryGetValue(relativePath, out var currentAsset))
            {
                currentAsset.Hash = hash;
                continue;
            }

            conflictFiles.Clear();
            foreach (var (key, (_, existingHash, _)) in Assets)
            {
                if (existingHash == hash && !fileSet.Contains(FromAssetPath(key)))
                    conflictFiles.Add(key);
            }

            if (conflictFiles.Count > 0)
            {
                var selectedIndex = conflictFiles.Count > 1 ? conflictResolver(conflictFiles) : 0;
                if (selectedIndex < 0 || selectedIndex >= conflictFiles.Count)
                    selectedIndex = 0;

                var selectedKey = conflictFiles[selectedIndex];
                Assets[relativePath] = new AssetManager.Asset(Assets[selectedKey].Guid, hash, Assets[selectedKey].Properties);
                Assets.Remove(selectedKey);
            }
            else
            {
                Assets[relativePath] = new AssetManager.Asset(Guid.NewGuid(), hash, GenerateProperties(file));
            }
        }

        var missingPaths = Assets.Keys
            .Where(path => !Path.Exists(FromAssetPath(path)))
            .ToArray();
        foreach (var path in missingPaths)
            Assets.Remove(path);
    }

    public string ToAssetPath(string path) => Path.GetRelativePath(AssetDirectory, path);

    public string FromAssetPath(string path) => Path.GetFullPath(path, AssetDirectory);

    public YamlMappingNode? GetProperties(string path) => Assets[path]?.Properties;

    public Guid? GetGuid(string path) => Assets[path]?.Guid;

    public void ChangeGuid(string path, Guid guid)
    {
        if (Assets[path] is null)
            return;

        Assets[path].Guid = guid;
    }

    public void Move(string fromPath, string toPath)
    {
        var fromAssetPath = NormalizeToAssetPath(fromPath);
        var toAssetPath = NormalizeToAssetPath(toPath);
        if (!Assets.TryGetValue(fromAssetPath, out var asset))
            return;

        Assets[toAssetPath] = asset;
        Assets.Remove(fromAssetPath);
        File.Move(FromAssetPath(fromAssetPath), FromAssetPath(toAssetPath));
    }

    public void Delete(string path)
    {
        var assetPath = NormalizeToAssetPath(path);
        Assets.Remove(assetPath);
        var fullPath = FromAssetPath(assetPath);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    public void Add(string path, Guid guid)
    {
        var fullPath = Path.GetFullPath(path);
        string hash;
        using (var stream = File.OpenRead(fullPath))
            hash = HashHelper.GenerateSha256(stream);

        Assets[ToAssetPath(fullPath)] = new AssetManager.Asset(guid, hash, GenerateProperties(fullPath));
    }

    public void Save(string path)
    {
        var node = new YamlMappingNode();
        foreach (var (key, (guid, hash, data)) in Assets)
        {
            node.Add(key, new YamlMappingNode
            {
                { "Guid", guid.ToString() },
                { "Hash", hash },
                { "Data", data }
            });
        }

        using var writer = new StreamWriter(path);
        new YamlStream { new YamlDocument(node) }.Save(writer, false);
    }

    public void Load(string path)
    {
        Assets.Clear();

        var stream = new YamlStream();
        using (var reader = new StreamReader(path))
            stream.Load(reader);

        foreach (var document in stream.Documents)
        {
            if (document.RootNode is not YamlMappingNode assets)
                continue;

            foreach (var (key, value) in assets)
            {
                if (key is not YamlScalarNode assetPath || assetPath.Value == null)
                    continue;
                if (value is not YamlMappingNode assetData)
                    continue;
                if (assetData["Guid"] is not YamlScalarNode guidNode || !Guid.TryParse(guidNode.Value, out var guid))
                    continue;
                if (assetData["Hash"] is not YamlScalarNode hashNode || hashNode.Value == null)
                    continue;
                if (assetData["Data"] is not YamlMappingNode data)
                    continue;

                Assets[assetPath.Value] = new AssetManager.Asset(guid, hashNode.Value, data);
            }
        }
    }

    public static (AssetBundle? bundle, string type) Deserialize(string path)
    {
        var data = File.ReadAllBytes(path);
        foreach (var (serializer, type) in Serializers)
        {
            try
            {
                return (serializer.Deserialize(data), type);
            }
            catch
            {
                // Probe the next serializer.
            }
        }

        throw new NotSupportedException("Could not find serializer type for " + path);
    }

    private string NormalizeToAssetPath(string path)
    {
        var fullPath = Path.GetFullPath(path);
        return fullPath.StartsWith(AssetDirectory, StringComparison.OrdinalIgnoreCase)
            ? ToAssetPath(fullPath)
            : path;
    }

    private static YamlMappingNode GenerateProperties(string path)
    {
        var properties = new YamlMappingNode();
        var extension = Path.GetExtension(path);
        switch (extension)
        {
            case ".scene":
                properties.Add("Content", "Scene");
                SetContainerProperties(path, properties);
                break;
            case ".lang":
                properties.Add("Content", "Localization");
                SetContainerProperties(path, properties);
                break;
            case ".asset":
                SetContainerProperties(path, properties);
                break;
            case ".shader":
                properties.Add("Type", "Shader");
                break;
            case ".csh":
                properties.Add("Type", "Compiled Shader");
                break;
            case ".nic":
            case ".png":
            case ".jpg":
            case ".jpeg":
            case ".bmp":
            case ".tga":
            case ".hdr":
                properties.Add("Type", "Image");
                properties.Add("Codec",
                    extension.Equals(".jpg", StringComparison.InvariantCultureIgnoreCase)
                        ? "JPEG"
                        : extension[1..].ToUpperInvariant());
                break;
            case ".cs":
                properties.Add("Type", "Code");
                break;
            case ".ttf":
                properties.Add("Type", "Font");
                properties.Add("Render", LoadTarget.Normal.ToString());
                properties.Add("Size", "26.6");
                break;
            case ".txt":
                properties.Add("Type", "Text");
                break;
            case ".xml":
                if (Path.GetExtension(path[..^4]) == ".shader")
                    properties.Add("Type", "Shader");
                else
                    TrySetContainerProperties(path, properties, "Text");
                break;
            case ".json":
            case ".yaml":
            case ".yml":
                TrySetContainerProperties(path, properties, "Text");
                break;
            default:
                TrySetContainerProperties(path, properties, "Binary");
                break;
        }

        return properties;
    }

    private static void TrySetContainerProperties(string path, YamlMappingNode properties, string fallbackType)
    {
        try
        {
            SetContainerProperties(path, properties);
        }
        catch
        {
            properties.Add("Type", fallbackType);
        }
    }

    private static void SetContainerProperties(string path, YamlMappingNode properties)
    {
        var serializer = ComputeSerializerType(path);
        properties.Add("Type", "Container");
        if (serializer.StartsWith("Compressed", StringComparison.Ordinal))
        {
            properties.Add("CompressionLevel", CompressionLevel.Optimal.ToString());
            properties.Add("CompressionMethod", serializer.Replace("Compressed ", "", StringComparison.Ordinal));
            serializer = "Binary";
        }

        properties.Add("Serializer", serializer);
    }

    private static string ComputeSerializerType(string path)
    {
        var data = File.ReadAllBytes(path);
        foreach (var (serializer, type) in Serializers)
        {
            try
            {
                serializer.Deserialize(data);
                return type;
            }
            catch
            {
                // Probe the next serializer.
            }
        }

        throw new NotSupportedException("Could not find serializer type for " + path);
    }
}
