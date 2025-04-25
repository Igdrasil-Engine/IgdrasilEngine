using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.Assets;
using static IgdrasilEngine.Engine.Igdrasil;
using WindowOptions = IgdrasilEngine.Engine.Graphics.WindowOptions;

namespace IgdrasilEngine.Engine;

public static class IgdrasilStaticLoader
{
    private static readonly List<string> Paths = [];
    private static readonly AssetBundle Bundle = [];
    private static readonly Dictionary<Type, object> AssetLoaders = new();

    static IgdrasilStaticLoader()
    {
        AddAssetLoader((AssetRegistry.Item item, BinaryAsset asset) => 
            Resources.Add(item.Path, asset.Data));
        AddAssetLoader((AssetRegistry.Item item, ImageAsset asset) =>
        {
            var img = asset.Decode();
            LoadTexture(item.Name, img);
            // Resources.Add(item.Path, img);
        });
        AddAssetLoader((AssetRegistry.Item item, ShaderProgram asset) => 
            LoadShader(item.Name, asset.Scripts));
        AddAssetLoader((AssetRegistry.Item item, TextAsset asset) => 
            Resources.Add(item.Path, asset.Text));
        AddAssetLoader((AssetRegistry.Item item, FontAsset asset) => 
            Resources.Add(item.Path, new Font(item.Name, asset.Data, asset.Size, asset.Target)));
        AddAssetLoader((AssetRegistry.Item item, BinaryAsset asset) => 
            Resources.Add(item.Path, asset.Data));
    }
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
            
            foreach (var guid in bundle.GUIDs) 
                Bundle.Add(bundle[guid]);
        }
        Paths.Clear();
    }
    public static void Unpack()
    {
        if (Bundle.Deserialize(Guid.Empty) is not AssetRegistry registry)
            throw new NullReferenceException("Failed to load asset registry!");

        foreach (var item in registry.Items)
        {
            if (!Bundle.TryDeserialize(item.Guid, out var obj)) continue;
            if (obj == null || !AssetLoaders.ContainsKey(obj.GetType()))
                Resources.Add(item.Path, obj);
            else
            {
                var loader = AssetLoaders[obj.GetType()];
                loader.GetType().GetMethod("Invoke")?.Invoke(loader, [item, obj]);
            }
        }
        Bundle.Clear();
    }

    public static void AddAssetLoader<T>(Action<AssetRegistry.Item, T> assetLoader) => 
        AssetLoaders[typeof(T)] = assetLoader;
}