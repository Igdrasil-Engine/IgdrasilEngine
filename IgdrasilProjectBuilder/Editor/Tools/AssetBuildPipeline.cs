using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.Loaders;
using IgdrasilEngine.Engine.Utils.Structures;
using System.Reflection;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Editor.Tools;

public sealed class AssetBuildPipeline
{
    private readonly AssetIndex _assetIndex;
    private readonly AssetBuildPipelineOptions _options;
    private readonly List<IAssetImporter> _importers;
    private readonly List<IPackingRule> _packingRules;
    private readonly Dictionary<string, AssetBundle> _bundleBuffer = new(StringComparer.OrdinalIgnoreCase);
    private GL? _graphicsApi;

    public AssetBuildPipeline(
        AssetIndex assetIndex,
        AssetBuildPipelineOptions? options = null,
        IEnumerable<IAssetImporter>? importers = null,
        IEnumerable<IPackingRule>? packingRules = null)
    {
        _assetIndex = assetIndex;
        _options = options ?? new AssetBuildPipelineOptions();
        _importers = importers?.ToList() ?? CreateDefaultImporters();
        _packingRules = packingRules?
            .OrderByDescending(rule => rule.Priority)
            .ToList() ?? [];
    }

    public bool PackAssets(string outputDirectory, IAssetBundleSerializer serializer, string rootBundleName = "assets")
    {
        if (!Directory.Exists(_assetIndex.AssetDirectory))
            return false;

        _bundleBuffer.Clear();

        IWindow? window = null;
        if (_options.CompileShaders)
        {
            window = Window.Create(new WindowOptions
            {
                IsVisible = false,
                Size = new Vector2D<int>(1, 1),
                Title = string.Empty,
                VideoMode = VideoMode.Default,
                API = GraphicsAPI.Default
            });
            window.Initialize();
            _graphicsApi = GL.GetApi(window);
        }

        try
        {
            var registry = new AssetRegistry();
            foreach (var (relativePath, (guid, _, properties)) in _assetIndex.Assets)
            {
                var sourcePath = _assetIndex.FromAssetPath(relativePath);
                var initialName = Path.GetFileNameWithoutExtension(sourcePath);
                var import = ImportAsset(sourcePath, properties, initialName);
                if (import.Asset is null)
                    continue;

                var packingContext = new AssetPackingContext
                {
                    Guid = guid,
                    SourcePath = sourcePath,
                    RelativePath = relativePath,
                    Name = import.Name,
                    Properties = properties,
                    Asset = import.Asset
                };

                var bundleName = PackIntoBundle(packingContext, rootBundleName);
                registry.AddItem(new AssetRegistry.Item(
                    guid,
                    relativePath.Replace(Path.GetExtension(sourcePath), "", StringComparison.Ordinal),
                    import.Name,
                    $"{bundleName}.bin"));
            }

            PackIntoBundle(
                new AssetPackingContext
                {
                    Guid = Guid.Empty,
                    SourcePath = Path.Combine(_assetIndex.AssetDirectory, rootBundleName),
                    RelativePath = rootBundleName,
                    Name = Path.GetFileNameWithoutExtension(rootBundleName),
                    Properties = new YamlMappingNode
                    {
                        { "Type", "Container" },
                        { "Content", "Registry" }
                    },
                    Asset = registry
                },
                rootBundleName);
            foreach (var (name, bundle) in _bundleBuffer)
                File.WriteAllBytes(Path.Combine(outputDirectory, $"{name}.bin"), serializer.Serialize(bundle));
        }
        finally
        {
            if (_graphicsApi is not null)
            {
                _graphicsApi.Dispose();
                _graphicsApi = null;
            }

            if (window is not null)
            {
                window.Close();
                window.Dispose();
            }
        }

        return true;
    }

    public object? GetAsset(string assetPath, out string name)
    {
        var fullPath = _assetIndex.FromAssetPath(assetPath);
        name = Path.GetFileNameWithoutExtension(fullPath);
        var properties = _assetIndex.GetProperties(assetPath)
                         ?? throw new InvalidOperationException($"Asset properties were not found for '{assetPath}'.");
        return ImportAsset(fullPath, properties, name).Asset;
    }

    public void LoadAssetsIntoStaticLoader()
    {
        var bundleField = typeof(IgdrasilStaticLoader)
            .GetField("Bundle", BindingFlags.NonPublic | BindingFlags.Static);
        var bundle = bundleField?.GetValue(null) as AssetBundle
                     ?? throw new WhatTheFuckException("IgdrasilStaticLoader does not expose the internal Bundle field.");

        var registry = new AssetRegistry();
        foreach (var (relativePath, (guid, _, properties)) in _assetIndex.Assets)
        {
            var sourcePath = _assetIndex.FromAssetPath(relativePath);
            var initialName = Path.GetFileNameWithoutExtension(sourcePath);
            var import = ImportAsset(sourcePath, properties, initialName);
            if (import.Asset is null)
                continue;

            if (import.Asset is not AssetBundle nestedBundle)
            {
                bundle.Serialize(guid, import.Asset);
            }
            else
            {
                foreach (var (key, type) in nestedBundle.Types)
                    bundle.Types.Add(key, type);
                foreach (var nestedGuid in nestedBundle.Guids)
                    bundle.Add(nestedBundle[nestedGuid]);
            }

            registry.AddItem(new AssetRegistry.Item(
                guid,
                relativePath.Replace(Path.GetExtension(sourcePath), "", StringComparison.Ordinal),
                import.Name));
        }

        bundle.Serialize(Guid.Empty, registry);
    }

    private AssetImportResult ImportAsset(string sourcePath, YamlMappingNode properties, string currentName)
    {
        var assetType = (properties["Type"] as YamlScalarNode)?.Value
                        ?? throw new NotSupportedException($"Asset type is not defined for '{sourcePath}'.");
        var context = new AssetImportContext
        {
            SourcePath = sourcePath,
            Properties = properties,
            AssetType = assetType,
            CompileShaders = _options.CompileShaders,
            PackCode = _options.PackCode,
            CurrentName = currentName,
            GraphicsApi = _graphicsApi,
            VulkanShaderCompiler = _options.VulkanShaderCompiler
        };

        var importer = _importers.FirstOrDefault(candidate => candidate.CanImport(context))
                       ?? throw new NotSupportedException($"Unknown asset type: {assetType}");
        return importer.Import(context);
    }

    private string PackIntoBundle(AssetPackingContext context, string defaultBundleName)
    {
        var selectedName = defaultBundleName;
        foreach (var rule in _packingRules)
            selectedName = rule.PackTo(context, selectedName, _bundleBuffer.Keys);

        if (!_bundleBuffer.TryGetValue(selectedName, out var bundle))
        {
            bundle = new AssetBundle();
            _bundleBuffer[selectedName] = bundle;
        }

        if (context.Asset is not AssetBundle nestedBundle)
        {
            bundle.Serialize(context.Guid, context.Asset);
        }
        else
        {
            foreach (var (key, type) in nestedBundle.Types)
                bundle.Types.Add(key, type);
            foreach (var nestedGuid in nestedBundle.Guids)
                bundle.Add(nestedBundle[nestedGuid]);
        }

        return selectedName;
    }

    private static List<IAssetImporter> CreateDefaultImporters() =>
    [
        new ContainerAssetImporter(),
        new AudioAssetImporter(),
        new ShaderAssetImporter(),
        new CompiledShaderAssetImporter(),
        new ImageAssetImporter(),
        new TextAssetImporter(),
        new CodeAssetImporter(),
        new FontAssetImporter(),
        new BinaryAssetImporter()
    ];
}
