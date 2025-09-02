using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.Assets;
using IgdrasilEngine.Engine.Runtime.ResourceManagement;
using static IgdrasilEngine.Engine.Igdrasil;
using WindowOptions = IgdrasilEngine.Engine.Graphics.WindowOptions;

namespace IgdrasilEngine.Engine;

public static class IgdrasilStaticLoader
{
    private static readonly List<string> Paths = [];
    private static readonly AssetBundle Bundle = [];
    public static bool IsDebug { get; set; }

    public static bool SendExceptions { get; set; } = true;
    public static string StartScene { get; set; } = "";
    public static WindowOptions Options { get; set; } = WindowOptions.Default;
    public static int ThreadCount { get; set; } = 8;
    
    public static void AddPackagePath(string path) => Paths.Add(path);
    public static void DeserializePackages(IAssetBundleSerializer serializer)
    {
        foreach (var path in Paths) 
        {
            var bundle = serializer.Deserialize(File.ReadAllBytes(path));
            if (bundle is null) throw new Exception($"Failed to load package {path}!");
            
            foreach (var (name, type) in bundle.Types) 
                Bundle.Types.Add(name, type);
            
            foreach (var guid in bundle.Guids) 
                Bundle.Add(bundle[guid]);
        }
        Paths.Clear();
    }
    public static void Unpack()
    {
        var logger = GetLogger("Static Resource Loader");
        ChangeAssetManager(new DynamicAssetManager());
        if (Bundle.Deserialize(Guid.Empty) is not AssetRegistry registry)
            throw new NullReferenceException("Failed to load asset registry!");

        foreach (var item in registry.Items)
        {
            logger.Info($"Loading asset {item.AssetPath}...");
            if (!Bundle.TryDeserialize(item.Guid, out var obj)) continue;
            if (obj == null) continue;
            AssetManager.LoadAsset(item.AssetPath, obj);
        }
        Bundle.Clear();
    }
}