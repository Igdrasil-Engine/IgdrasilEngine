using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.Assets;
using IgdrasilEngine.Engine.Runtime.ResourceManagement;
using IgdrasilEngine.Engine.Runtime.Task;
using IgdrasilLogging.Engine.Logging;
using static IgdrasilEngine.Engine.Igdrasil;
using WindowOptions = IgdrasilEngine.Engine.Graphics.WindowOptions;

namespace IgdrasilEngine.Engine.Loaders;

public static class IgdrasilDynamicLoader
{
    public static string RootPath = "root.bin";

    public static bool IsDebug { get; set; }

    public static bool SendExceptions { get; set; } = true;
    public static string StartScene { get; set; } = "";
    public static WindowOptions Options { get; set; } = WindowOptions.Default;
    public static int ThreadCount { get; set; } = 8;

    private static IAssetBundleSerializer _serializer;
    private static Dictionary<string, AssetRegistry.Item> _registry;
    private static ILogger _logger;
    
    public static void Initialize(IAssetBundleSerializer serializer, bool staticAssetManager = false)
    {
        _serializer = serializer;
        ChangeAssetManager(staticAssetManager ? new StaticAssetManager() : new DynamicAssetManager());
        var bundle = serializer.Deserialize(File.ReadAllBytes(RootPath));
        if (bundle is null) throw new Exception($"Failed to load root package {RootPath}!");
        if (bundle.Deserialize(Guid.Empty) is not AssetRegistry registry)
            throw new NullReferenceException("Failed to load asset registry!");
        _registry = registry.Items.ToDictionary(x => x.AssetPath, x => x);
        _logger = GetLogger("Dynamic Resource Loader");
        TaskManager.AddTask(BackgroundResourceLoader);
    }

    private static readonly Dictionary<string, List<AssetRegistry.Item>> RequestedResources = [];
    private static void BackgroundResourceLoader()
    {
        if (RequestedResources.Count > 0)
        {
            RequestedResources.Clear();
            foreach (var requestedAsset in AssetManager.RequestedAssets)
                if (_registry.TryGetValue(requestedAsset, out var item))
                {
                    if (item.Bundle == null) throw new Exception($"Failed to load asset {requestedAsset}!");
                    if (!RequestedResources.TryGetValue(item.Bundle, out var list))
                        RequestedResources[item.Bundle] = list = [];
                    list.Add(item);
                }
                else throw new Exception($"Failed to load asset {requestedAsset}!");

            foreach (var (bundlePath, items) in RequestedResources)
            {
                _logger.Info($"Loading asset bundle {bundlePath}...");
                var bundle = _serializer.Deserialize(File.ReadAllBytes(bundlePath));
                if (bundle == null) throw new Exception($"Failed to load bundle {bundlePath}!");
                foreach (var item in items)
                {
                    _logger.Info($"Loading asset {item.AssetPath}...");
                    if (!bundle.TryDeserialize(item.Guid, out var obj)) continue;
                    if (obj == null) continue;
                    AssetManager.LoadAsset(item.AssetPath, obj);
                }
            }
        }
        
        TaskManager.AddTask(BackgroundResourceLoader);
    }
}