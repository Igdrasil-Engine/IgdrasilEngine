using System.IO.Compression;
using IgdrasilEngine.Editor.IO.Assets;
using IgdrasilEngine.Engine.Audio;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.IO.Container;
using IgdrasilEngine.Engine.Utils;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Editor.Tools;

public static class AssetManager
{
    private static readonly Dictionary<string, (Guid guid, string hash, YamlMappingNode properties)> Assets = new();
    
    public static void UpdateAssetRegistry(string directory, Func<IEnumerable<string>, int> conflictResolver)
    {
        List<string> conflictFiles = new();
        var files = Directory.GetFiles(directory, "*", SearchOption.AllDirectories);
        foreach (var file in files)
        {
            string hash;
            using(var stream = File.OpenRead(file))
                hash = Hash.GenerateSha256(stream);
            
            if (Assets.TryGetValue(file, out var value))
                Assets[file] = (value.guid, hash, properties: value.properties);
            else
            {
                conflictFiles.Clear();
                foreach (var (key, (_, h, _)) in Assets)
                    if (hash == h && files.Contains(key))
                        conflictFiles.Add(key);

                if (conflictFiles.Count > 0)
                {
                    var key = conflictFiles.Count > 1 ? conflictFiles[conflictResolver.Invoke(conflictFiles)] : conflictFiles[0];
                    Assets[file] = (Assets[key].guid, hash, properties: Assets[key].properties);
                    Assets.Remove(key);
                }
                else Assets.Add(file, (Guid.NewGuid(), hash, new YamlMappingNode()));
            }
        }
        
        foreach (var key in Assets.Keys.Where(key => !files.Contains(key)))
            Assets.Remove(key);
    }

    public static YamlMappingNode GetProperties(string path)
    {
        return Assets[path].properties;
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
    
    public static AssetBundle BuildAssetBundle()
    {
        var container = new AssetBundle();
        foreach (var (path, (guid, _, properties)) in Assets)
        {
            var obj = BuildAsset(properties, path);
            if (obj is not AssetBundle c)
                container.Serialize(guid, obj);
            else
                foreach (var g in c.GUIDs)
                    container.Add(c[g]);
        }

        return container;
    }

    private static object BuildAsset(YamlMappingNode properties, string path)
    {
        switch ((properties["Type"] as YamlScalarNode)?.Value)
        {
            case "Container":
            {
                var data = File.ReadAllBytes(path);
                AssetBundle? container;
                var serializer = (properties["Serializer"] as YamlScalarNode)?.Value;
                container = serializer switch
                {
                    "Binary" => Enum.TryParse<CompressionLevel>(
                        (properties["CompressionLevel"] as YamlScalarNode)?.Value, out var compressionLevel)
                        ? new AssetBundleCompressedSerializer(compressionLevel).Deserialize(data)
                        : new AssetBundleBinarySerializer().Deserialize(data),
                    "JSON" => new AssetBundleJsonSerializer().Deserialize(data),
                    "Property" => new AssetBundlePropertySerializer().Deserialize(data),
                    "XML" => new AssetBundleXmlSerializer().Deserialize(data),
                    "YAML" => new AssetBundleYamlSerializer().Deserialize(data),
                    _ => throw new NotSupportedException($"Unknown serializer type: {serializer}")
                };
                if (container == null)
                    throw new NullReferenceException("File not deserialized!");
                return container;
            }
            case "Audio":
            {
                var image = AudioFile.Load(path);
                var codec = Enum.Parse<AudioAsset.Codec>((properties["Codec"] as YamlScalarNode)?.Value!);
                
                return new AudioAsset(image, codec, codec =>
                {
                    if (properties[codec.ToString()] is YamlSequenceNode node)
                    {
                        return node.SelectMany(yamlNode =>
                        {
                            if (yamlNode is YamlScalarNode scalar && int.TryParse(scalar.Value, out var value))
                                return new[] { value };
                            return Array.Empty<int>();
                        }).ToArray();
                    }
                    return Array.Empty<int>();
                });
            }
            case "Image":
            {
                using var stream = File.OpenRead(path);
                var image = new RawImage(stream);
                var codec = Enum.Parse<ImageAsset.Codec>((properties["Codec"] as YamlScalarNode)?.Value!);
                
                return new ImageAsset(image, codec, codec =>
                {
                    if (properties[codec.ToString()] is YamlSequenceNode node)
                    {
                        return node.SelectMany(yamlNode =>
                        {
                            if (yamlNode is YamlScalarNode scalar && int.TryParse(scalar.Value, out var value))
                                return new[] { value };
                            return Array.Empty<int>();
                        }).ToArray();
                    }
                    return Array.Empty<int>();
                });
            }
            case "Text":
            {
                return new TextAsset(File.ReadAllText(path));
            }
            default:
            {
                return new DataAsset(File.ReadAllBytes(path));
            }
        }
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
        new YamlStream { new YamlDocument(node) }.Save(writer);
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
                
                Assets[assetPath.Value] = (guid, hashNode.Value, data);
            }
        }
    }
}