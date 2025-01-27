using IgdrasilEngine.Editor;
using IgdrasilEngine.Editor.Assets;
using IgdrasilEngine.Editor.Tools;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.Render.Structures;
using IgdrasilEngine.Engine.SceneManagement;
using static IgdrasilEngine.Engine.Igdrasil;
using WindowOptions = IgdrasilEngine.Engine.Graphics.WindowOptions;

namespace IgdrasilEngine.Engine;

public static class IgdrasilLoader
{
    private static readonly List<string> Paths = new();
    private static readonly AssetBundle Bundle = new();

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

    public static Guid LoadAssets()
    { 
        var registry = new AssetRegistry();
        foreach (var (rel, (guid, _, properties)) in AssetManager.Assets)
        {
            var path = AssetManager.FromAssetPath(rel);
            var name = Path.GetFileNameWithoutExtension(path);
            
            var asset = AssetPacker.GetAsset(path, properties, false, ref name);
            if (asset == null) continue;
            if (asset is not AssetBundle bundle)
                Bundle.Serialize(guid, asset);
            else
            {
                foreach (var (key, type) in bundle.Types)
                    Bundle.Types.Add(key, type);
            
                foreach (var g in bundle.GUIDs)
                    Bundle.Add(bundle[g]);
            }
            registry.AddItem(new AssetRegistry.Item(
                guid, 
                rel.Replace(Path.GetExtension(path), ""), 
                name));
        }
        var registryGuid = Guid.NewGuid();
        Bundle.Serialize(registryGuid, registry);
        return registryGuid;
    }

    public static void Run(Guid entrypoint)
    {
        Initialize(Options, ThreadCount);
        Unpack(entrypoint);
        Start(StartScene, !IsDebug, SendExceptions);
    }

    public static void Unpack(Guid entrypoint)
    {
        if (Bundle.Deserialize(entrypoint) is not AssetRegistry registry)
            throw new NullReferenceException("Failed to load asset registry!");

        foreach (var item in registry.Items)
        {
            if (!Bundle.TryDeserialize(item.Guid, out var obj)) continue;
            switch (obj)
            {
                case AudioAsset image:
                    Resources.Add(item.Path, image.Decode());
                    break;
                case BinaryAsset binary:
                    Resources.Add(item.Path, binary.Data);
                    break; 
                case ImageAsset image:
                    var img = image.Decode();
                    LoadTexture(item.Name, img);
                    // Resources.Add(item.Path, img);
                    break;
                case ShaderProgram shader:
                    LoadShader(item.Name, shader.Scripts);
                    break;
                case TextAsset text:
                    Resources.Add(item.Path, text.Text);
                    break;
                case FontAsset font:
                    Resources.Add(item.Path, new Font(item.Name, font.Data, font.Size, font.Target));
                    break;
                case CompiledShaderProgram shader:
                    LoadShader(item.Name, shader);
                    break;
                case Scene scene:
                    SceneManager.Add(item.Name, scene);
                    break;
                case CodeAsset: 
                    break;
                default:
                    Resources.Add(item.Path, obj);
                    break;
            }
        }
        Bundle.Clear();
    }
}