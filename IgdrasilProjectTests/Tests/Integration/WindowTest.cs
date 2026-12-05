using IgdrasilEngine.Editor.Tools;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Drawables;
using IgdrasilEngine.Engine.Graphics.Projections;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;
using IgdrasilEngine.Engine.Input;
using IgdrasilEngine.Engine.Legacy.SceneRendering;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.IO.Assets;
using IgdrasilEngine.Engine.Loaders;
using IgdrasilEngine.Engine.Mathematics.Boxes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Render.Systems;
using IgdrasilEngine.Engine.Runtime.Loading;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Tilemap;
using IgdrasilEngine.Engine.Transformables;
using IgdrasilLogging.Engine.Logging;
using IgdrasilProjectTests.Controllers;
using IgdrasilProjectTests.Controllers.Components;
using Silk.NET.OpenGL;
using Renderer = IgdrasilEngine.Engine.Render.Systems.Renderer;

namespace IgdrasilProjectTests.Tests.Integration;

[TestFixture]
public class WindowTest
{
    [Test]
    public void StartWindowTest()
    {
        var scene = new Scene();
        Igdrasil.InitializeWindow(WindowOptions.Default);
        LegacySceneHost.Initialize();
        SceneManager.Add("scene", scene);
        SceneManager.Load("scene");
        Igdrasil.Start();
    }

    [Test]
    public void StartGameTest()
    {
        // var root = Directory.GetCurrentDirectory();
        // foreach (var file in Directory.GetFiles($"{root}/Data", "*.bin", SearchOption.AllDirectories))
        // IgdrasilLoader.AddPackagePath(file);
        // IgdrasilLoader.DeserializePackages(new AssetBundleBinarySerializer());
        // IgdrasilLoader.Run(Guid.Parse(""));

        File.Delete("Assets/Scenes/Game.scene");
        File.Delete("Assets/Shaders/Unlit.shader");
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Shaders");
        var yamlSerializer = new AssetBundleYamlSerializer();
        AssetManager.AssetDir += "/Assets";
        AssetManager.UpdateAssetRegistry(_ => 0);

        var game = new Scene();
        game.Systems.Add(new Renderer());
        game.Systems.Add(new ResourceLoader<Font>());
        game.Systems.Add(new GameInitializationController());

        var cameraState = new Camera
        {
            Viewport = new Viewport(CameraProjections.Orthographic,
                new IVector2(320, 180), 5, -10, 10),
            BackgroundColor = new FVector4(0.145f, 0.075f, 0.102f, 1)
        };
// Tilemap
        var tilemapCollection = new Collection();
        var tilemapEntity = new Entity { Name = "Tilemap" };
        tilemapEntity.AddComponent(new FTransform3D
        {
            Scale = new FVector3(1, -1, 1)
        });
        var tilemap = new Tilemap<Tile>
        {
            TileMaterials = [new Material("Unlit")],
            GridSize = new FVector2(0.3f, 0.3f),
        };
        var uvScale = new FVector2(0.1f, 0.1f);

        AddTileToTilemap(tilemap, "unresolved_simple",
            "Tileset", uvScale, new IVector2(9, 7));

        AddTileToTilemap(tilemap, "up_left_simple",
            "Tileset", uvScale, new IVector2(0, 0));
        AddTileToTilemap(tilemap, "up_right_simple",
            "Tileset", uvScale, new IVector2(5, 0));
        AddTileToTilemap(tilemap, "down_left_simple",
            "Tileset", uvScale, new IVector2(0, 4));
        AddTileToTilemap(tilemap, "down_right_simple",
            "Tileset", uvScale, new IVector2(5, 4));
        AddTileToTilemap(tilemap, "inverse_down_left_simple",
            "Tileset", uvScale, new IVector2(3, 5));
        AddTileToTilemap(tilemap, "inverse_down_right_simple",
            "Tileset", uvScale, new IVector2(0, 5));
        for (var x = 1; x <= 4; x++)
        {
            AddTileToTilemap(tilemap, $"up_simple_{x}",
                "Tileset", uvScale, new IVector2(x, 0));
            for (var y = 1; y <= 3; y++)
                AddTileToTilemap(tilemap, $"mid_simple_{x}_{y}",
                    "Tileset", uvScale, new IVector2(x + 5, y - 1));
            AddTileToTilemap(tilemap, $"down_simple_{x}",
                "Tileset", uvScale, new IVector2(x, 4));
        }

        for (var y = 1; y <= 3; y++)
        {
            AddTileToTilemap(tilemap, $"left_simple_{y}",
                "Tileset", uvScale, new IVector2(0, y));
            AddTileToTilemap(tilemap, $"right_simple_{y}",
                "Tileset", uvScale, new IVector2(5, y));
        }


        tilemapEntity.AddComponent(tilemap);
        tilemapCollection.Entities.Add(tilemapEntity);
// tilemapCollection.Systems.Add(new TilemapColliderController());
        game.Collections.Add("tilemap", tilemapCollection);

// Cursor
        var pointerCollection = new Collection();
        var cursor = new Entity { Name = "Cursor" };
        cursor.AddComponent(new FTransform3D
        {
            Scale = new FVector3(0.1f, 0.1f, 1),
            Position = new FVector3(0, 0, -1)
        });
        var cursorSprite = new Sprite
        {
            TextureName = "Point"
        };
        cursor.AddComponent(new SingleMaterialRenderData()
        {
            Drawable = cursorSprite,
            Material = new Material("Unlit")
        });
        var cursorControllerSupplier = new CursorControllerSupplier<Tile>
        {
            State = cameraState,
            Tilemap = tilemap,
            Type = CursorControllerSupplier<Tile>.CursorType.Free
        };
        cursor.AddComponent(cursorControllerSupplier);
        pointerCollection.Entities.Add(cursor);
        pointerCollection.Systems.Add(new CursorController<Tile>());
        game.Collections.Add("pointer", pointerCollection);

// Camera
        var cameraCollection = new Collection();
        var camera = new Entity { Name = "Camera" };
        camera.AddComponent(new FTransform3D());
        camera.AddComponent(new CameraControllerSupplier<Tile>
        {
            Tilemap = tilemap,
            Cursor = cursorControllerSupplier,
            MovementSpeed = 5f
        });
        camera.AddComponent(cameraState);
        cameraCollection.Entities.Add(camera);
        var leftTileNames = new[]
        {
            "left_simple_1",
            "left_simple_2",
            "left_simple_3",
            "up_left_simple"
        };
        var rightTileNames = new[]
        {
            "right_simple_1",
            "right_simple_2",
            "right_simple_3",
            "up_right_simple"
        };
        var upTileNames = new[]
        {
            "up_simple_1",
            "up_simple_2",
            "up_simple_3",
            "up_simple_4"
        };
        cameraCollection.Systems.Add(new CameraController<Tile>
        {
            MidTileNames =
            [
                "mid_simple_1_1",
                "mid_simple_2_1",
                "mid_simple_3_1",
                "mid_simple_4_1",

                "mid_simple_1_2",
                "mid_simple_2_2",
                "mid_simple_3_2",
                "mid_simple_4_2",

                "mid_simple_1_3",
                "mid_simple_2_3",
                "mid_simple_3_3",
                "mid_simple_4_3"
            ],
            LeftTileNames = leftTileNames,
            RightTileNames = rightTileNames,
            UpTileNames = upTileNames,
            DownTileNames =
            [
                "down_simple_1",
                "down_simple_2",
                "down_simple_3",
                "down_simple_4"
            ],
            UpLeftTileNames = leftTileNames,
            UpRightTileNames = rightTileNames,
            DownLeftTileNames =
            [
                "down_left_simple"
            ],
            DownRightTileNames =
            [
                "down_right_simple"
            ],
            InverseUpLeftTileNames = upTileNames,
            InverseUpRightTileNames = upTileNames,
            InverseDownLeftTileNames =
            [
                "inverse_down_left_simple"
            ],
            InverseDownRightTileNames =
            [
                "inverse_down_right_simple"
            ]
        });
        cameraCollection.Systems.Add(new CameraProcessor());
        game.Collections.Add("camera", cameraCollection);

        GenerateAsset("Scenes/Game.scene", game, yamlSerializer);
        GenerateShaderAsset("Shaders/Unlit.shader", new ShaderProgram([
            new ShaderScript(ShaderType.VertexShader,
                """
                        #version 330 core
                        
                        layout(location = 0) in vec3 Position;
                        layout(location = 1) in vec2 UV;
                        
                        uniform mat4 world_to_view;
                        uniform mat4 object_to_world;
                        
                        out vec2 uv;
                        
                        void main(void)
                        {
                            uv = UV;
                        
                            vec4 pos = world_to_view * object_to_world * vec4(Position, 1.0);
                            gl_Position = pos / pos.w;
                        }    
                """),

            new ShaderScript(ShaderType.FragmentShader,
                """
                        
                        #version 330

                        out vec4 outputColor;

                        uniform vec4 color;
                        in vec2 uv;

                        uniform sampler2D tex;

                        void main()
                        {
                            outputColor = texture(tex, uv) * color;
                        }
                """)
        ]));

        var serializer = new AssetBundleBinarySerializer();
        AssetPacker.CompileShaders = false;
        AssetPacker.PackAssets(Directory.GetCurrentDirectory(), serializer);

        IgdrasilStaticLoader.AddPackagePath($"{Directory.GetCurrentDirectory()}/assets.bin");
        IgdrasilStaticLoader.DeserializePackages(serializer);
// AssetPacker.LoadAssets();

        Igdrasil.ModifyLoggerContext(TestContext.Out);
        Igdrasil.LogLevel = LoggingLevel.All;
        OpenGL.Initialize();
        Igdrasil.InitializeWindow(WindowOptions.Default);
        LegacySceneHost.Initialize(new Dictionary<string, string>
            {
                { "Game", "Scenes/Game.scene" }
            }
        );
        SceneManager.Add("Game", game);
        // InputSystem.Initialize();
        IgdrasilStaticLoader.Unpack();
        Igdrasil.Window.OnLoad += () => SceneManager.Load("Game");
        Igdrasil.Start(false, false);
    }

    private void GenerateAsset<T>(string path, T obj, IAssetBundleSerializer serializer) where T : GameObject
    {
        var bundle = new AssetBundle();
        bundle.Serialize(obj);
        path = AssetManager.FromAssetPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, serializer.Serialize(bundle));
        AssetManager.Add(path, obj.GUID);
        Console.WriteLine($"{obj.GetType().Name} {path} Generated");
    }

    private void GenerateShaderAsset(string path, ShaderProgram obj)
    {
        var guid = Guid.NewGuid();
        path = AssetManager.FromAssetPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        obj.Save(path);
        AssetManager.Add(path, guid);
        Console.WriteLine($"{obj.GetType().Name} {path} Generated");
    }

    private void AddTileToTilemap(Tilemap<Tile> tilemap, string name, string textureName, FVector2 scale, IVector2 pos) =>
        tilemap.AddTileToTilemap(name, new Tile(
            textureName,
            new FBox2(
                (pos.X + 0.05f) * scale.X,
                (pos.Y + 0.05f) * scale.Y,
                (pos.X + 0.95f) * scale.X,
                (pos.Y + 0.95f) * scale.Y
            )
            // , colliders
        ));
}
