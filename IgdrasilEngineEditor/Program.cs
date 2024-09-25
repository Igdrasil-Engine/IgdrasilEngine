// using IgdrasilEngine.Engine.Math.Vectors;
//
//
// const int min = 1;
// const int max = 4;
//
// for (var sy = min; sy <= max; sy++)
// for (var sx = min; sx <= max; sx++)
// {
//     var size = new Vector2I(sx, sy);
//     var mtx = $"Matrix{size.X}x{size.Y}";
//
//     var str = $"public struct {mtx}\n{{\n";
//     for (var y = 1; y <= size.Y; y++)
//     for (var x = 1; x <= size.X; x++)
//         str += $"\tpublic readonly float M{y}{x};\n";
//
//     str += $"\n\tpublic {mtx}(\n\t";
//     for (var y = 1; y <= size.Y; y++)
//     {
//         str += "\t";
//         for (var x = 1; x <= size.X; x++)
//             str += $"float m{y}{x}, ";
//         str += "\n\t";
//     }
//
//     str = str[..^4] + ") {\n";
//     for (var y = 1; y <= size.Y; y++)
//     for (var x = 1; x <= size.X; x++)
//         str += $"\t\tM{y}{x} = m{y}{x};\n";
//     str += "\t}\n";
//
//     str += $"\n\tpublic {mtx}(float value) {{\n";
//     for (var y = 1; y <= size.Y; y++)
//     for (var x = 1; x <= size.X; x++)
//         str += $"\t\tM{y}{x} = value;\n";
//     str += "\t}\n";
//
//     str += $"\n\tpublic Matrix{size.Y}x{size.X} Transpose => new (\n\t\t";
//     for (var x = 1; x <= size.X; x++)
//     {
//         for (var y = 1; y <= size.Y; y++)
//             str += $"M{y}{x}, ";
//
//         str += "\n\t\t";
//     }
//
//     str = str[..^5] + "\n\t);\n";
//
//     str += $"\n\tpublic static {mtx} operator +({mtx} a, {mtx} b)";
//     str += $"\n\t{{\n\t\treturn new {mtx}(\n\t\t\t";
//     for (var y = 1; y <= size.Y; y++)
//     {
//         for (var x = 1; x <= size.X; x++)
//             str += $"a.M{y}{x} + b.M{y}{x}, ";
//
//         str += "\n\t\t\t";
//     }
//
//     str = str[..^6] + "\n\t\t);\n\t}\n";
//
//     str += $"\n\tpublic static {mtx} operator -({mtx} a, {mtx} b)";
//     str += $"\n\t{{\n\t\treturn new {mtx}(\n\t\t\t";
//     for (var y = 1; y <= size.Y; y++)
//     {
//         for (var x = 1; x <= size.X; x++)
//             str += $"a.M{y}{x} - b.M{y}{x}, ";
//
//         str += "\n\t\t\t";
//     }
//
//     str = str[..^6] + "\n\t\t);\n\t}\n";
//
//     for (var i = min; i <= max; i++)
//     {
//         str += $"\n\tpublic static Matrix{i}x{size.Y} operator *({mtx} a, Matrix{i}x{size.X} b)";
//         str += $"\n\t{{\n\t\treturn new Matrix{i}x{size.Y}(\n\t\t\t";
//
//         for (var y = 1; y <= size.Y; y++)
//         {
//             for (var x = 1; x <= i; x++)
//             {
//                 str += $"a.M{y}1 * b.M1{x}";
//                 for (var j = 2; j <= size.X; j++)
//                     str += $" + a.M{y}{j} * b.M{j}{x}";
//                 str += ",\n\t\t\t";
//             }
//         }
//
//         str = str[..^5] + "\n\t\t);\n\t}\n";
//     }
//
//     str += "}";
//     File.WriteAllText($"D:\\Projects\\C#Projects\\Auximun\\IgdrasilEngineEditor\\{mtx}.cs", str);
//     Console.WriteLine(mtx);
// }

// using Veldrid;
// using Veldrid.StartupUtilities;
// using static IgdrasilEngine.Engine.IgdrasilEngine;
//
//
// Initialize(new WindowCreateInfo
// {
//     WindowTitle = "Test",
//     WindowWidth = 1280,
//     WindowHeight = 720,
//     X = 100,
//     Y = 100,
//     WindowInitialState = WindowState.Normal
// }, GraphicsBackend.Vulkan, new GraphicsDeviceOptions
// {
//     Debug = true,
//     HasMainSwapchain = true,
//     PreferDepthRangeZeroToOne = true,
//     PreferStandardClipSpaceYDirection = true,
//     ResourceBindingModel = ResourceBindingModel.Default,
//     SwapchainDepthFormat = PixelFormat.R32_Float,
//     SwapchainSrgbFormat = false,
//     SyncToVerticalBlank = true
// });
//
//
// Start();

// using System.IO.Compression;
// using IgdrasilEngine.Editor.Attributes;
// using IgdrasilEngine.Engine.Graphics.Structures;
// using IgdrasilEngine.Engine.IO;
// using IgdrasilEngine.Engine.IO.Container;
// using IgdrasilEngine.Engine.IO.Container.Serializers;
//
//
// var container = new UniversalObjectContainer();
// var guid1 = Guid.NewGuid();
// var a1 = new A("Object A1", 174, new []{ -17, 32, 44 });
// container.Serialize(guid1, a1);
//
// var a2 = new A("Object A2", 133, new []{ 24, 15, -22 });
// var b = new B("Object B", 13.774f, a2);
// a2.Val = b;
// var guid2 = Guid.NewGuid();
// container.Serialize(guid2, b);
//
// var guid3 = Guid.NewGuid();
// using (var stream = new FileStream(@"D:\Data\_Minecraft\minecraft\textures\item\amethyst_shard.png", FileMode.Open))
//     container.Serialize(guid3, new RawImage(stream));
//
// var dec = container.Deserialize<B>(guid2);
//
// var xmlB = YamlUtils.Serialize(b);
// var xmlDec = YamlUtils.Serialize(dec);
// Console.WriteLine(xmlB);
// Console.WriteLine(xmlDec);
// Console.WriteLine(xmlB == xmlDec);
//
// var serializer = new JsonContainerSerializer(true);
// ContainerIO.Save(@"D:\Projects\C#Projects\Auximun\IgdrasilEngineEditor\test.txt", serializer, container);
// Console.WriteLine(container.ToString(new XmlContainerSerializer()));
//
// container = ContainerIO.Load(@"D:\Projects\C#Projects\Auximun\IgdrasilEngineEditor\test.txt", serializer);
// Console.WriteLine(container?.ToString(new XmlContainerSerializer()));
//
//
// [Serializable]
// public class A
// {
//     [SerializableField] public string Text;
//     [SerializableField] public uint Number;
//     [SerializableField] public int[] Metrics;
//     [SerializableField] public B Val;
//
//     private A() { }
//
//     public A(string text, uint number, int[] metrics)
//     {
//         Text = text;
//         Number = number;
//         Metrics = metrics;
//     }
// }
// [Serializable]
// public class B
// {
//     [SerializableField] public string Text;
//     [SerializableField] public float Module;
//     [SerializableField] public A Val;
//
//     private B() { }
//
//     public B(string text, float module, A val)
//     {
//         Text = text;
//         Module = module;
//         Val = val;
//     }
// }


// (int, (int, int[])[])[] s1 = {
//     (1, new[] {(1, new[] {1})}), 
//     (2, new[] {(1, new[] {2})}),
//     (3, new[] {(1, new[] {3})})
// };
// var s2 = Multiply(s1, s1);
//
// var val = "";
// foreach (var (id, items) in Multiply(s2, s1))
// {
//     var sum = "";
//     foreach (var (count, members) in items)
//     {
//         if (count == 0) continue;
//         if (count != 1) sum += $"{count} * ";
//         sum = members.Aggregate(sum, (current, member) => current + $"b{member} * ");
//         sum = sum[..^3] + " + ";
//     }
//
//     val += $"y^{id} * ({sum[..^3]}) + ";
// }
// Console.Write(val[..^3]);
// return;
//
// (int, (int, int[])[])[] Multiply((int, (int, int[])[])[] a, (int, (int, int[])[])[] b)
// {
//     var result = new Dictionary<int, (int, int[])[]>();
//     var sum = new Dictionary<string, (int, int[])>();
//     foreach (var (idA, itemsA) in a)
//     foreach (var (idB, itemsB) in b)
//     {
//         sum.Clear();
//         foreach (var (countA, mulA) in itemsA)
//         foreach (var (countB, mulB) in itemsB)
//         {
//             var mul = mulA.Concat(mulB).ToArray();
//             Array.Sort(mul);
//             var prev = sum.GetValueOrDefault(string.Join(" ", mul), (0, mul));
//             sum[string.Join(" ", mul)] = (prev.Item1 + countA * countB, prev.Item2); 
//         }
//         
//         if (result.TryGetValue(idA + idB, out var mulOld))
//             foreach (var (count, mul) in mulOld)
//             {
//                 var prev = sum.GetValueOrDefault(string.Join(" ", mul), (0, mul));
//                 sum[string.Join(" ", mul)] = (prev.Item1 + count, prev.Item2); 
//             }
//         
//         result[idA + idB] = sum.Select(pair => pair.Value).ToArray();
//     }
//
//     return result.Select(pair => (pair.Key, pair.Value)).ToArray();
// }

// using System.IO.Compression;
// using IgdrasilEngine.Engine.Graphics.Projections;
// using IgdrasilEngine.Engine.Graphics.Structures;
// using IgdrasilEngine.Engine.IO.Encoding;
// using IgdrasilEngine.Engine.Math.Box;
// using IgdrasilEngine.Engine.Math.Vectors;
// using IgdrasilEngine.Game.Components;
//
// var codec = new NighthoggImageCodec
// {
//     AlphaBits = 4,
//     AlphaMultiplierBits = 2,
//     ColorBits = 6,
//     LuminanceBits = 8
// };
// var paths = new[]{
//     @"D:\Projects\C#Projects\Auximun\IgdrasilEngineEditor\bottle.png",
//     @"D:\Projects\C#Projects\Auximun\IgdrasilEngineEditor\coin.png",
//     @"D:\Projects\C#Projects\Auximun\IgdrasilEngineEditor\test.jpg"
// };
// foreach (var path in paths)
// {
//     Console.WriteLine($"File: {path}");
//     using var input = new FileStream(path, FileMode.Open);
//     var image = new RawImage(input);
//     using var encoded = codec.Encode(image);
//     var optimalRate = (float) image.Data.Length / encoded.Length;
//     Console.WriteLine($"Optimal Compression Rate: {optimalRate}");
//     
//     var restored = codec.Decode(encoded);
//     using(var output = new FileStream($"{path}_restored.png", FileMode.Create))
//         restored.SavePng(output);
//
//     using(var compressed = File.Open($"{path}_restored.{NighthoggImageCodec.FormatName}", FileMode.Create))
//         using(var deflate = new DeflateStream(compressed, CompressionLevel.Optimal))
//             deflate.Write(((MemoryStream) encoded).ToArray());
//
//     long pngSize;
//     using (var file = File.Open($"{path}_restored.png", FileMode.Open))
//         pngSize = file.Length;
//         
//     long sicSize;
//     using (var file = File.Open($"{path}_restored.{NighthoggImageCodec.FormatName}", FileMode.Open))
//         sicSize = file.Length;
//
//     var realRate = (float) pngSize / sicSize;
//     Console.WriteLine($"Real Compression Rate: {realRate}");
//     Console.WriteLine($"Compression Rate Proportion: {realRate / optimalRate}");
//     Console.WriteLine();
// }

// File: D:\Projects\C#Projects\Auximun\IgdrasilEngineEditor\bottle.png
//     Optimal Compression Rate: 1,943074
// Real Compression Rate: 1,3484849
// Compression Rate Proportion: 0,69399565
//
// File: D:\Projects\C#Projects\Auximun\IgdrasilEngineEditor\coin.png
//     Optimal Compression Rate: 1,9357278
// Real Compression Rate: 1,5
// Compression Rate Proportion: 0,77490234
//
// File: D:\Projects\C#Projects\Auximun\IgdrasilEngineEditor\test.jpg
//     Optimal Compression Rate: 1,4093764
// Real Compression Rate: 1,3271344
// Compression Rate Proportion: 0,9416465

// using IgdrasilEngine.Engine.Graphics.Projections;
// using IgdrasilEngine.Engine.Graphics.Structures;
// using IgdrasilEngine.Engine.Math.Box;
// using IgdrasilEngine.Engine.Math.Matrices;
// using IgdrasilEngine.Engine.Math.Vectors;
// using IgdrasilEngine.Engine.Physics.Components;
//
// var t = new Transform(null);
// t.Position = new Vector2(125, 17);
// t.Scale = new Vector2(3, 2);
// var viewport = new Viewport(t, CameraProjections.Orthographic, 
//     new Vector2I(1280, 720), 1, -10, 10);
//
// var screen = new Vector2I(448, 117);
// Console.WriteLine($"Screen: {screen}");
// var world = viewport.ScreenToWorld(screen);
// Console.WriteLine($"World: {world}");
// Console.WriteLine($"Screen: {viewport.WorldToScreen(world)}\n");
//
// var viewMtx = Matrix4x4.Identity;
// Console.WriteLine($"View:\n{viewMtx}");
// var worldMtx = viewport.ViewToWorld(viewMtx);
// Console.WriteLine($"World:\n{worldMtx}");
// Console.WriteLine($"View:\n{viewport.WorldToView(worldMtx)}");

// using IgdrasilEngine.Editor.Tools;
// using IgdrasilEngine.Engine.Graphics.Structures;
//
// var paths = Directory.GetFiles(@"D:\Projects\C#Projects\Auximun\IgdrasilEngineEditor\2D Pixel Dungeon Asset Pack", "*.png", SearchOption.AllDirectories);
//
//
// var images = new RawImage[paths.Length];
// for (var i = 0; i < paths.Length; i++)
// {
//     Console.WriteLine($"File: {paths[i]}");
//     using var input = new FileStream(paths[i], FileMode.Open);
//     images[i] = new RawImage(input);
// }
//
// var atlas = AtlasGenerator.GenerateAtlas(images, out var remappers);
// using var output = new FileStream(@"D:\Projects\C#Projects\Auximun\IgdrasilEngineEditor\atlas.png", FileMode.Create);
// atlas.SavePng(output);

using IgdrasilEngine.Editor;
using IgdrasilEngine.Editor.Drawables;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Drawables;
using IgdrasilEngine.Engine.Graphics.Projections;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Input;
using IgdrasilEngine.Engine.Input.Actions;
using IgdrasilEngine.Engine.Input.Bindings.Mouse;
using IgdrasilEngine.Engine.Input.Interactions;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics;
using IgdrasilEngine.Engine.Physics.Components;
using IgdrasilEngine.Engine.Render;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Render.Systems;
using IgdrasilEngine.Engine.Runtime;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Tilemap;
using IgdrasilEngine.Engine.Tilemap.Collision;
using IgdrasilEngine.Engine.UI;
using IgdrasilEngine.Engine.UI.Systems;
using IgdrasilEngineEditor;
using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using static IgdrasilEngine.Engine.IgdrasilEngine;
using Button = IgdrasilEngine.Engine.UI.Components.Button;
using Random = IgdrasilEngine.Engine.Utils.Random;

var random = new Random();
Initialize(new WindowOptions {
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
}, RenderEngine.OpenGL, 8);


InputSystem.CurrentMapping = "Default";
var system = new InputSystem();
var invoker = new Event<Vector2I>();

TaskManager.AddTask(() =>
{
    InputSystem.SelectMouse(0);
    InputSystem.SelectKeyboard(0);
    
    var action = new ButtonAction(new SimpleInteraction());
    action.Performed += (device, _) =>
    {
        if (device is IMouse mouse)
            invoker.Invoke(new Vector2I((int) mouse.Position.X, (int) mouse.Position.Y));
    };

    action.AddBinding(InputSystem.CurrentMapping, new MouseClickBinding(MouseButton.Left));
    system.AddAction("Mouse Click", action);
});


// var font = new MeshTTF().Load(@"D:\Projects\C#Projects\Auximun\Auximun\Roboto\Roboto-Regular.ttf");
LoadShader("Unlit", new[]
{
    new ShaderScript(ShaderType.VertexShader, 
        """
        #version 330 core
        
        layout(location = 0) in vec2 Position;
        layout(location = 1) in vec2 UV;
        
        uniform mat4 transform;
        uniform float zIndex;
        
        out vec2 uv;
        
        void main(void)
        {
            uv = UV;
        
            vec4 pos = transform * vec4(Position, zIndex, 1.0);
            gl_Position = pos;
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
});

LoadShader("DefaultOutline", new[]
{
    new ShaderScript(ShaderType.VertexShader, 
        """
        #version 330 core

        layout(location = 0) in vec2 Position;
        layout(location = 1) in vec2 UV;

        uniform mat4 transform;
        uniform float zIndex;

        out vec2 uv;

        void main(void)
        {
            uv = UV;
        
            vec4 pos = transform * vec4(Position, zIndex, 1.0);
            gl_Position = pos;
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
            vec2 mod = 2 * abs(uv - 0.5);
            outputColor = color * pow(max(mod.x, mod.y), 10);
        }
        """)
});
var material = new Material("Unlit");

using (var stream = new FileStream(@"D:\Projects\C#Projects\Auximun\Auximun\coin.png", FileMode.Open))
{
    var coin = new RawImage(stream);
    coin.Parameters.Add(new RawImage.Parameter(TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest));
    coin.Parameters.Add(new RawImage.Parameter(TextureParameterName.TextureMagFilter, (int)TextureMinFilter.Nearest));
    LoadTexture("coin", coin);
}


using (var stream = new FileStream(@"D:\Projects\C#Projects\Auximun\Auximun\bottle.png", FileMode.Open))
{
    var bottle = new RawImage(stream)
    {
        Parameters =
        {
            new RawImage.Parameter(TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest),
            new RawImage.Parameter(TextureParameterName.TextureMagFilter, (int)TextureMinFilter.Nearest)
        }
    };
    LoadTexture("bottle", bottle);
}
// TextureBuffer.Load(@"D:\Projects\C#Projects\Auximun\Auximun\tex.yaml", new CompositeTextureYaml());

var scene = new Scene();
scene.Systems.Add(new Renderer());
scene.Systems.Add(new ButtonController());

var collection1 = new Collection();
var transform = AddComponent(collection1, "bottle", new Vector2(0, 0), null);
collection1.Systems.Add(new Rotate(1f));
scene.Collections["next1"] = collection1;
var collection2 = new Collection();
AddComponent(collection2, "coin",new Vector2(2, 2), null);
collection1.Collections["next"] = collection2;

collection1 = new Collection();
AddComponent(collection1, "coin",new Vector2(0, 4), transform);
// var text = new Entity();
// text.AddComponent(new TextRenderData()
// {
//     Text =
//     {
//         Font = font,
//         Content = "Hello world!"
//     }
// });
// var t = new Transform(text)
// {
//     Position = new Vector2(3, 3),
//     Rotation = 0,
//     Scale = new Vector2(1.3f, 1.3f),
//     Center = new Vector2(0, 0)
// };
// text.AddComponent(t);
// collection1.Entities.Add(text);
scene.Collections["next2"] = collection1;


var bvhDraw = new Collection();
var entity = new Entity();
entity.AddComponent(new Transform());
var transformBvhDrawable = new RectBVHDrawable<Transform>
{
    BVH = scene.Transforms,
    Color = Colors.Red
};
entity.AddComponent(new RectBVHRenderData<Transform>
{
    Drawable = transformBvhDrawable,
    ZIndex = -2.1f
});
var colliderBvhDrawable = new RectBVHDrawable<AbstractBoxCollider>
{
    BVH = Physics.GetColliders(),
    Color = Colors.Blue
};
entity.AddComponent(new RectBVHRenderData<AbstractBoxCollider>
{
    Drawable = colliderBvhDrawable,
    ZIndex = -2
});
bvhDraw.Entities.Add(entity);
scene.Collections["bvh"] = bvhDraw;


collection1 = new Collection();
var camera = new Entity();
var t = new Transform()
{
    Position = new Vector2(0, 0)
};
camera.AddComponent(t);
camera.AddComponent(new CameraState
{
    Viewport = new Viewport(t, CameraProjections.Orthographic, 
        new Vector2I(1280, 720), 40, -10, 10)
});

collection1.Entities.Add(camera);
collection1.Systems.Add(new Camera());
scene.Collections["camera"] = collection1;


 collection1 = new Collection
{
    // ExecuteParentSystems = false // Not need after tilemap render pipeline rewrite
};
var tilemapEntity = new Entity();
tilemapEntity.AddComponent(new Transform
{
    Scale = new Vector2(2, 2)
});
var tilemap = new Tilemap<TileWithColliders>
{
    Material = material,
    ZIndex = 1,
    GridSize = new Vector2(1, 1)
};
tilemap.AddTileToTilemap("coin", new TileWithColliders("coin", 
    new Box2(0.2f, 0.2f, 0.8f, 0.8f), new[] {
    new TileCollider()
}));
tilemap.AddTileToTilemap("bottle", new TileWithColliders("bottle", 
    new Box2(0.2f, 0.2f, 0.8f, 0.8f), new[] {
    new TileCollider()
}));
for (var y = -3; y <= 3; y++)
    for (var x = -3; x <= 3; x++)
        tilemap.SetTile(new Vector2I(x, y), (x + y) % 2 == 0 ? "coin" : "bottle");
tilemapEntity.AddComponent(tilemap);
collection1.Entities.Add(tilemapEntity);
collection1.Systems.Add(new Rotate(-0.1f));
collection1.Systems.Add(new TilemapColliderController());

var button = new Button(invoker);
button.OnClick += () => Console.WriteLine("Tilemap " + t.Position);
tilemapEntity.AddComponent(button);

scene.Collections["tilemap"] = collection1;


SceneManager.Add("test", scene);


// var container = new Container();
// // container.AddContent(new EngineRequest("AddTex", "coin", TextureBuffer.Get("coin")));
// // container.AddContent(new EngineRequest("AddTex", "bottle", TextureBuffer.Get("bottle")));
// container.AddContent(scene);
// container.AddContent(new[] {1, 2, 3});
// container.Save(@"D:\Projects\C#Projects\Auximun\Auximun\container.yaml", new ContainerYaml());
// container = Container.Load(@"D:\Projects\C#Projects\Auximun\Auximun\container.yaml", new ContainerYaml());
// TextureBuffer.Save(@"D:\Projects\C#Projects\Auximun\Auximun\tex.yaml", new CompositeTextureYaml());

// var localization = new Localization();
// localization.AddTranslation("slime", "Slime");
// localization.AddTranslation("stone", "Stone");
// localization.AddTranslation("wood", "Wood");
// LocalizationBuffer.Add("en", localization);
// localization = new Localization();
// localization.AddTranslation("slime", "Слизь");
// localization.AddTranslation("stone", "Камень");
// localization.AddTranslation("wood", "Дерево");
// LocalizationBuffer.Add("ru", localization);
// LocalizationBuffer.Save(@"D:\Projects\C#Projects\Auximun\Auximun\locale.yaml", new LanguageYaml());

Start("");
return;

Transform AddComponent(Collection s, string tex, Vector2 pos, Transform? parent)
{
    var entity = new Entity();

    var t = new Transform(parent)
    {
        Position = pos,
        Rotation = 0,
        Scale = new Vector2(1.3f, 1.3f),
        Center = new Vector2(0, 0)
    };
    entity.AddComponent(t);

    var drawable = new Sprite
    {
        TextureName = tex,
        UV = new Box2(0.2f, 0.2f, 0.8f, 0.8f)
    };
    entity.AddComponent(new SpriteRenderData
    {
        Material = material,
        Sprite = drawable,
        ZIndex = -(1f + random.NextNormalizedFloat())
    });
    var boxCollider = new BoxCollider()
    {
        // Scale = new Vector2(0.6f, 0.6f)
    };
    entity.AddComponent(boxCollider);
    var colliderDrawable = new BoxColliderDrawable
    {
        Collider = boxCollider,
        Color = Colors.Green
    };
    entity.AddComponent(new BoxColliderRenderData
    {
        Drawable = colliderDrawable,
        ZIndex = -(3f + random.NextNormalizedFloat())
    });

    var button = new Button(invoker);
    button.OnClick += () => Console.WriteLine(tex + " " + t.Position);
    entity.AddComponent(button);
    s.Entities.Add(entity);
    return t;
}


// using IgdrasilEngine.Engine.Utils;
//
// var tree = new SortedTree<Container>(Comparer<Container>.Create((a, b) => a.val - b.val));
// for (var i = 0; i < 10; i++)
//     tree.Add(new Container(Random.Shared.Next(100)));
//
// Console.WriteLine("Start:");
// tree.Execute(Console.WriteLine);
// Console.WriteLine();
//
// Console.WriteLine("Before Update:");
// tree.Execute(c => c.val = Random.Shared.Next(100));
// tree.Execute(Console.WriteLine);
// Console.WriteLine();
//
// tree.Update();
// Console.WriteLine("After Update:");
// tree.Execute(Console.WriteLine);
// Console.WriteLine();
// return;
//
// class Container
// {
//     public int val;
//
//     public Container(int val)
//     {
//         this.val = val;
//     }
//
//     public override string ToString()
//     {
//         return val.ToString();
//     }
// }

// using IgdrasilEngineEditor.Tools.Building;
//
// ProjectManager.Init();
// ProjectManager.Create(@"D:\Projects\C#Projects\Auximun\EditorTests\Data\Test", "Test", "0.5.0");
// ProjectManager.Update(_ => 0);
// ProjectManager.Save();
// return;