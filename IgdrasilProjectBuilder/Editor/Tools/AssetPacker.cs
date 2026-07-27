using System.IO.Compression;
using IgdrasilEngine.Editor.Build;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.Utils.Compression;
using IgdrasilEngine.Engine.Utils.Structures;
using IgdrasilEngine.Engine.Utils.Trees;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Editor.Tools;

public class AssetPacker
{
    private static readonly SortedTree<IPackingRule> Rules = new(
        Comparer<IPackingRule>.Create((rule1, rule2) => rule2.Priority - rule1.Priority));
    private static readonly List<string> Assemblies = [];
    private static readonly AssemblyBundleWriter AssemblyBundleWriter = new();

    public static bool CompileShaders = false;
    public static bool PackCode = false;

    public static void AddRule(IPackingRule rule) => Rules.Add(rule);

    public static void RemoveRule(IPackingRule rule) => Rules.Remove(rule);

    public static bool PackAssets(string directory, IAssetBundleSerializer serializer, string rootBundleName = "assets")
    {
        var pipeline = CreatePipeline();
        return pipeline.PackAssets(directory, serializer, rootBundleName);
    }

    public static object? GetAsset(string path, out string name)
    {
        var pipeline = CreatePipeline();
        return pipeline.GetAsset(path, out name);
    }

    public static IAssetBundleSerializer GetAssetBundleSerializer(YamlMappingNode properties)
    {
        var serializer = (properties["Serializer"] as YamlScalarNode)?.Value;
        return serializer?.ToLowerInvariant() switch
        {
            "binary" => CreateBinarySerializer(properties),
            "json" => new AssetBundleJsonSerializer(),
            "property" => new AssetBundlePropertySerializer(),
            "xml" => new AssetBundleXmlSerializer(),
            "yaml" => new AssetBundleYamlSerializer(),
            _ => throw new NotSupportedException($"Unknown serializer type: {serializer}")
        };
    }

    public static IAssetBundleSerializer GetAssetBundleSerializer(string serializer)
    {
        return serializer.ToLowerInvariant() switch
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
        var pipeline = CreatePipeline();
        pipeline.LoadAssetsIntoStaticLoader();
    }

    public static void AddAssembly(string filename) => Assemblies.Add(filename);

    public static void PackAssemblies(string filepath, string secret, CompressionLevel level = CompressionLevel.Optimal)
    {
        OrderAssemblies();
        var assemblyPaths = Assemblies.ToArray();
        Assemblies.Clear();
        AssemblyBundleWriter.Write(filepath, assemblyPaths, encrypt: true, secret, level);
    }

    private static AssetBuildPipeline CreatePipeline()
    {
        var rules = new List<IPackingRule>();
        Rules.Execute(rules.Add);

        return new AssetBuildPipeline(
            AssetManager.CurrentIndex,
            new AssetBuildPipelineOptions
            {
                CompileShaders = CompileShaders,
                PackCode = PackCode
            },
            packingRules: rules);
    }

    private static AssetBundleBinarySerializer CreateBinarySerializer(YamlMappingNode properties)
    {
        try
        {
            return new AssetBundleCompressedSerializer(
                Enum.Parse<CompressionLevel>((properties["CompressionLevel"] as YamlScalarNode)?.Value!),
                Enum.Parse<CompressionMethod>((properties["CompressionMethod"] as YamlScalarNode)?.Value!));
        }
        catch
        {
            return new AssetBundleBinarySerializer();
        }
    }

    private static void OrderAssemblies()
    {
        // Not needed yet.
    }
}



