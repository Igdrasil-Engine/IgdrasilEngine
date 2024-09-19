using Auximun;
using IgdrasilEngine.Editor;
using IgdrasilEngine.Editor.Drawables;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.ECS.Events;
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
using IgdrasilEngine.Engine.UI.Components;
using IgdrasilEngine.Engine.UI.Systems;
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
    Title = "Game",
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
    action.Performed += (device, o) =>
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
AddComponent(collection2, "coin",new Vector2(1, 1), null);
collection1.Collections["next"] = collection2;

collection1 = new Collection();
AddComponent(collection1, "coin",new Vector2(0, 2), transform);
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


// var bvhDraw = new Collection();
// var entity = new Entity();
// entity.AddComponent(new Transform());
// var transformBvhDrawable = new PointBVHDrawable<Transform>
// {
//     BVH = scene.Transforms,
//     Color = Colors.Red
// };
// entity.AddComponent(new PointBVHRenderData<Transform>
// {
//     Drawable = transformBvhDrawable,
//     ZIndex = -2.1f
// });
// var colliderBvhDrawable = new RectBVHDrawable<AbstractBoxCollider>
// {
//     BVH = Physics.GetColliders(),
//     Color = Colors.Blue
// };
// entity.AddComponent(new RectBVHRenderData<AbstractBoxCollider>
// {
//     Drawable = colliderBvhDrawable,
//     ZIndex = -2
// });
// bvhDraw.Entities.Add(entity);
// scene.Collections["bvh"] = bvhDraw;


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
tilemap.AddTileToTilemap("coin", new TileWithColliders("coin", new[]
{
    new TileCollider()
}));
tilemap.AddTileToTilemap("bottle", new TileWithColliders("bottle", new[]
{
    new TileCollider()
}));
for (var y = -10; y <= 10; y++)
    for (var x = -10; x <= 10; x++)
        tilemap.SetTile(new Vector2I(x, y), (x + y) % 2 == 0 ? "coin" : "bottle");
tilemapEntity.AddComponent(tilemap);
collection1.Entities.Add(tilemapEntity);
// collection1.Systems.Add(new Rotate(-0.1f));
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