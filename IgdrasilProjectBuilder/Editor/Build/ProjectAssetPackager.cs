using IgdrasilEngine.Editor.Tools;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;

namespace IgdrasilEngine.Editor.Build;

public sealed class ProjectAssetPackager
{
    public string Pack(AssetPackRequest request)
    {
        Directory.CreateDirectory(request.OutputDirectory);

        var outputPath = Path.Combine(request.OutputDirectory, request.RootBundleName);
        var serializer = new AssetBundleBinarySerializer();
        if (Directory.Exists(request.AssetDirectory))
        {
            var assetIndex = new AssetIndex(request.AssetDirectory);
            assetIndex.Synchronize(_ => 0);
            var packingRules = request.PackingRules
                .Select(rule => new ManifestAssetPackingRule(
                    rule.BundleName,
                    rule.Priority,
                    rule.PathStartsWith,
                    rule.AssetType,
                    rule.Content,
                    rule.Extensions))
                .Cast<IPackingRule>()
                .ToArray();
            var pipeline = new AssetBuildPipeline(
                assetIndex,
                new AssetBuildPipelineOptions
                {
                    CompileShaders = false,
                    PackCode = false,
                    VulkanShaderCompiler = request.VulkanShaderCompiler
                },
                packingRules: packingRules);
            pipeline.PackAssets(
                request.OutputDirectory,
                serializer,
                Path.GetFileNameWithoutExtension(request.RootBundleName));
            return outputPath;
        }

        var bundle = new AssetBundle();
        bundle.Serialize(Guid.Empty, new AssetRegistry());
        File.WriteAllBytes(outputPath, serializer.Serialize(bundle));
        return outputPath;
    }
}
