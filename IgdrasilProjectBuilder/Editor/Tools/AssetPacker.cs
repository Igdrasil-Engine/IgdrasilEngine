using System.Globalization;
using System.IO.Compression;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Audio;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.IO.Assets;
using IgdrasilEngine.Engine.Loaders;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;
using IgdrasilEngine.Engine.Utils.Structures;
using SharpFont;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Editor.Tools;

public class AssetPacker
{
    private static GL _gl; 
    private static readonly Dictionary<string, AssetBundle> Buffer = new();
    private static readonly SortedTree<IPackingRule> Rules = new(
        Comparer<IPackingRule>.Create((rule1, rule2) => rule2.Priority - rule1.Priority));
    private static readonly List<PackedAssembly> Assemblies = [];
    
    public static void AddRule(IPackingRule rule) => Rules.Add(rule);
    public static void RemoveRule(IPackingRule rule) => Rules.Remove(rule);

    public static bool CompileShaders = false;
    public static bool PackCode = false;
    
    public static bool PackAssets(string directory, IAssetBundleSerializer serializer, string rootBundleName = "assets")
    {
        if (!Directory.Exists(directory)) return false;
        Buffer.Clear();

        IWindow? window = null;
        if (CompileShaders)
        {
            window = Window.Create(new WindowOptions {
                IsVisible = false,
                Size = new Vector2D<int>(1, 1),
                Title = "",
                VideoMode = VideoMode.Default,
                API = GraphicsAPI.Default
            });
            window.Initialize();
            _gl = GL.GetApi(window);
        }
        
        var registry = new AssetRegistry();
        foreach (var (rel, (guid, _, properties)) in AssetManager.Assets)
        {
            var path = AssetManager.FromAssetPath(rel);
            var name = Path.GetFileNameWithoutExtension(path);
            var asset = GetAsset(path, properties, CompileShaders, ref name);
            if (asset == null) continue;
            var bundleName = PackInBundle(asset, guid, rootBundleName);
            registry.AddItem(new AssetRegistry.Item(
                guid, 
                rel.Replace(Path.GetExtension(path), ""), 
                name,
                $"{bundleName}.bin"));
        }
        PackInBundle(registry, Guid.Empty, rootBundleName);
        foreach (var (name, bundle) in Buffer)
            File.WriteAllBytes($"{directory}/{name}.bin", serializer.Serialize(bundle));
        
        if (CompileShaders)
        {
            _gl.Dispose();
            window?.Close();
            window?.Dispose();
        }

        return true;
    }

    private static string PackInBundle(object data, Guid guid, string defaultBundleName)
    {
        var selectedName = defaultBundleName;
        Rules.Execute(rule => selectedName = rule.PackTo(data, selectedName, Buffer.Keys));
        if (!Buffer.TryGetValue(selectedName, out var selected))
        {
            selected = new AssetBundle();
            Buffer.Add(selectedName, selected);
        }

        if (data is not AssetBundle bundle)
            selected.Serialize(guid, data);
        else
        {
            foreach (var (key, type) in bundle.Types)
                selected.Types.Add(key, type);
            
            foreach (var g in bundle.Guids)
                selected.Add(bundle[g]);
        }

        return selectedName;
    }

    public static object? GetAsset(string path, out string name)
    {
        var fsPath = AssetManager.FromAssetPath(path);
        name = Path.GetFileNameWithoutExtension(fsPath);
        return GetAsset(fsPath, AssetManager.GetProperties(path), false, ref name);
    }

    private static object? GetAsset(string path, YamlMappingNode properties, bool compileShaders, ref string name)
    {
        // TODO: Rewrite
        switch ((properties["Type"] as YamlScalarNode)?.Value?.ToLower())
        {
            case "container":
            {
                var data = File.ReadAllBytes(path);
                var container = GetAssetBundleSerializer(properties).Deserialize(data);
                return container ?? throw new NullReferenceException("File not deserialized!");
            }
            case "audio":
            {
                var image = AudioFile.Decode(path);
                var codec = Enum.Parse<AudioAsset.Codec>((properties["Codec"] as YamlScalarNode)?.Value!);
                
                return new AudioAsset(image, codec, codec =>
                {
                    var key = codec.ToString();
                    if (properties.Children.ContainsKey(key) && properties[key] is YamlSequenceNode node)
                    {
                        return node.SelectMany(yamlNode =>
                        {
                            if (yamlNode is YamlScalarNode scalar && int.TryParse(scalar.Value, out var value))
                                return new[] { value };
                            return [];
                        }).ToArray();
                    }
                    return [];
                });
            }
            case "shader":
            {
                var asset = new ShaderProgram(path);
                if (asset.Name != null) name = asset.Name;
                
                if (!compileShaders) return asset;
                return CompiledShaderProgram.Compile(_gl, asset.Scripts);
            }
            case "compiled shader":
            {
                using var stream = File.OpenRead(path);
                return new CompiledShaderProgram(stream);
            }
            case "image":
            {
                using var stream = File.OpenRead(path);
                var image = new RawImage(stream);
                var codec = Enum.Parse<ImageAsset.Codec>((properties["Codec"] as YamlScalarNode)?.Value ?? nameof(ImageAsset.Codec.NIC));

                return new ImageAsset(image, codec, c =>
                {
                    var key = c.ToString();
                    if (properties.Children.ContainsKey(key) && properties[key] is YamlSequenceNode node)
                    {
                        return node.SelectMany(yamlNode =>
                        {
                            if (yamlNode is YamlScalarNode scalar && int.TryParse(scalar.Value, out var value))
                                return new[] { value };
                            return [];
                        }).ToArray();
                    }
                    return [];
                });
            }
            case "text":
                return new TextAsset(File.ReadAllText(path));
            case "code":
            {
                if (PackCode) 
                    return new CodeAsset(File.ReadAllText(path));
                return null;
            }
            case "font":
            { 
                var target = Enum.Parse<LoadTarget>((properties["Render"] as YamlScalarNode)?.Value ?? LoadTarget.Normal.ToString());
                var size = float.Parse((properties["Size"] as YamlScalarNode)?.Value ?? "26.6", CultureInfo.InvariantCulture);
                return new FontAsset(File.ReadAllBytes(path), target, size);
            }
            case "binary":
                return new BinaryAsset(File.ReadAllBytes(path));
            default:
                throw new NotSupportedException($"Unknown asset type: {properties["Type"]}");
        }
    }

    public static IAssetBundleSerializer GetAssetBundleSerializer(YamlMappingNode properties)
    {
        var serializer = (properties["Serializer"] as YamlScalarNode)?.Value;
        return serializer?.ToLower() switch 
        {
            "binary" => AssetBundleBinarySerializer(),
            "json" => new AssetBundleJsonSerializer(),
            "property" => new AssetBundlePropertySerializer(),
            "xml" => new AssetBundleXmlSerializer(),
            "yaml" => new AssetBundleYamlSerializer(),
            _ => throw new NotSupportedException($"Unknown serializer type: {serializer}")
        };

        AssetBundleBinarySerializer AssetBundleBinarySerializer()
        {
            try
            {
                return new AssetBundleCompressedSerializer(
                    Enum.Parse<CompressionLevel>((properties["CompressionLevel"] as YamlScalarNode)?.Value), 
                    Enum.Parse<CompressionMethod>((properties["CompressionMethod"] as YamlScalarNode)?.Value));
            }
            catch
            {
                return new AssetBundleBinarySerializer();
            }
        }
    }
    public static IAssetBundleSerializer GetAssetBundleSerializer(string serializer)
    {
        return serializer.ToLower() switch 
        {
            "binary" => new AssetBundleBinarySerializer(),
            "json" => new AssetBundleJsonSerializer(),
            "property" => new AssetBundlePropertySerializer(),
            "xml" => new AssetBundleXmlSerializer(),
            "yaml" => new AssetBundleYamlSerializer(),
            _ => throw new NotSupportedException($"Unknown serializer type: {serializer}")
        };
    }
    
    public static void LoadAssets()
    {
        var obj = typeof(IgdrasilStaticLoader)
            .GetField("Bundle", MemberType.NonPublicStatic)?.GetValue(null);
        if (obj is not AssetBundle assetBundle)
            throw new WhatTheFuckException("In IngdrasilLodaer not exists Bundle field???");
        
        var registry = new AssetRegistry();
        foreach (var (rel, (guid, _, properties)) in AssetManager.Assets)
        {
            var path = AssetManager.FromAssetPath(rel);
            var name = Path.GetFileNameWithoutExtension(path);
            
            var asset = AssetPacker.GetAsset(path, properties, false, ref name);
            if (asset == null) continue;
            if (asset is not AssetBundle bundle)
                assetBundle.Serialize(guid, asset);
            else
            {
                foreach (var (key, type) in bundle.Types)
                    assetBundle.Types.Add(key, type);
            
                foreach (var g in bundle.Guids)
                    assetBundle.Add(bundle[g]);
            }
            registry.AddItem(new AssetRegistry.Item(
                guid, 
                rel.Replace(Path.GetExtension(path), ""), 
                name));
        }
        assetBundle.Serialize(Guid.Empty, registry);
    }
    
    
    public static void AddAssembly(string filename) => Assemblies.Add(new PackedAssembly(filename));

    public static void PackAssemblies(string filepath, string secret, CompressionLevel level = CompressionLevel.Optimal)
    {
        OrderAssemblies();
        using var dataStream = new MemoryStream();
        using var writer = new BinaryWriter(dataStream);
        writer.Write(Assemblies.Count);
        foreach (var assembly in Assemblies)
            assembly.Save(writer);
        Assemblies.Clear();
        writer.Flush();
        using var compressed = CompressionHelper.Compress(dataStream, level, CompressionMethod.Brotli);
        using var encrypted = EncryptionHelper.AesEncrypt(
            compressed, 
            EncryptionHelper.AesCreateKey(secret), 
            EncryptionHelper.AesCreateIV(secret)
        );
        using var stream = File.Open(filepath, FileMode.Create, FileAccess.Write, FileShare.None);
        encrypted.CopyTo(stream);
    }

    private static void OrderAssemblies()
    {
        // Not needed
    }
}
