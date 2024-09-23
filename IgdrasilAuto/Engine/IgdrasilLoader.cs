using System.IO.Compression;
using IgdrasilAuto.Editor.Packing;
using IgdrasilAuto.Editor.Packing.Assets;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.SceneManagement;
using Silk.NET.Maths;
using Silk.NET.Windowing;
using static IgdrasilEngine.Engine.IgdrasilEngine;

namespace IgdrasilAuto.Engine;

public static class IgdrasilLoader
{
    private static readonly List<string> Paths = new();
    private static AssetBundle Bundle;

    public static bool IsDebug = false;
    public static string StartScene = "";
    public static WindowOptions Options = new()
    {
        API = GraphicsAPI.None,
        Position = new Vector2D<int>(100, 100),
        Size = new Vector2D<int>(1280, 720),
        Title = "Test",
        WindowBorder = WindowBorder.Fixed,
        FramesPerSecond = 60,
        UpdatesPerSecond = -1,
        PreferredDepthBufferBits = 32,
        VideoMode = VideoMode.Default,
        VSync = false
    };
    public static RenderEngine Engine = RenderEngine.OpenGL;
    public static int Threads = 8;

    public static void AddPackagePath(string path) => Paths.Add(path);
    public static void DeserializePackages(IAssetBundleSerializer serializer)
    {
        foreach (var path in Paths)
        {
            var bundle = serializer.Deserialize(File.ReadAllBytes(path));
            if (bundle is null) throw new Exception($"Failed to load package {path}");
            foreach (var guid in bundle.GUIDs) 
                Bundle.Add(bundle[guid]);
        }
        Paths.Clear();
    }
    public static void Run(Guid entrypoint)
    {
        Initialize(Options, Engine, Threads);
        Unpack(entrypoint);
        Start(StartScene, !IsDebug);
    }

    private static void Unpack(Guid entrypoint)
    {
        if (Bundle.Deserialize(entrypoint) is not AssetRegistry registry)
            throw new NullReferenceException("Failed to load asset registry!");

        foreach (var item in registry.Items)
        {
            var obj = Bundle.Deserialize(item.Guid);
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
                    Resources.Add(item.Path, img);
                    break;
                case ShaderAsset shader:
                    LoadShader(item.Name, shader.Scripts);
                    break;
                case TextAsset text:
                    Resources.Add(item.Path, text.Text);
                    break;
                case CompiledShaderProgram shader:
                    LoadShader(item.Name, shader);
                    break;
                case Scene scene:
                    SceneManager.Add(item.Name, scene);
                    break;
                default:
                    Resources.Add(item.Path, obj);
                    break;
            }
        }

        Bundle.Clear();
    }
}