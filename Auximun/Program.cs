using Auximun;
using IgdrasilEngine.w_Old.Engine.ECS;
using IgdrasilEngine.w_Old.Engine.Graphics.Buffers;
using IgdrasilEngine.w_Old.Engine.Graphics.Drawables;
using IgdrasilEngine.w_Old.Engine.Graphics.Structures;
using IgdrasilEngine.w_Old.Engine.SceneManagement;
using IgdrasilEngine.w_Old.Structure.Materials;
using IgdrasilEngine.w_Old.Structure.Render.Components;
using IgdrasilEngine.w_Old.Structure.Render.Systems;
using IgdrasilEngine.w_Old.Structure.Tilemap;
using IgdrasilEngine.w_Old.Structure.UI.Components;
using IgdrasilEngine.w_Old.Structure.UI.Systems;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using static IgdrasilEngine.Engine.IgdrasilEngine;
using Transform = IgdrasilEngine.w_Old.Structure.Objects.Components.Transform;

Initialize(new NativeWindowSettings
{
    API = ContextAPI.OpenGL,
    APIVersion = new Version(4,6),
    ClientSize = new Vector2i(1280, 720),
    Title = "Game",
    WindowBorder = WindowBorder.Fixed,
    Flags = ContextFlags.Default,
    Profile = ContextProfile.Core,
    AutoIconify = true,
    DepthBits = 32,
    Vsync = VSyncMode.Adaptive
});

// var font = new MeshTTF().Load(@"D:\Projects\C#Projects\Auximun\Auximun\Roboto\Roboto-Regular.ttf");
var material = new UnlitSpriteMaterial();

var texture = new Texture(@"D:\Projects\C#Projects\Auximun\Auximun\coin.png")
{
    MinFilter = TextureMinFilter.Nearest,
    MagFilter = TextureMagFilter.Nearest
};
TextureBuffer.Add("coin", texture);

texture = new Texture(@"D:\Projects\C#Projects\Auximun\Auximun\bottle.png")
{
    MinFilter = TextureMinFilter.Nearest,
    MagFilter = TextureMagFilter.Nearest
};
TextureBuffer.Add("bottle", texture);
// TextureBuffer.Load(@"D:\Projects\C#Projects\Auximun\Auximun\tex.yaml", new CompositeTextureYaml());

AddSpriteFromTexture("coin");
AddSpriteFromTexture("bottle");

var scene = new Scene();
scene.Systems.Add(new Renderer());
scene.Systems.Add(new ButtonController(true));

var collection1 = new Collection();
var transform = AddComponent(collection1, "bottle", new Vector2(0, 0), null);
collection1.Systems.Add(new Rotate(true, 1f));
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


collection1 = new Collection();
var camera = new Entity();
camera.AddComponent(new Transform(camera));
camera.AddComponent(new CameraState
{
    Context = GetRenderContext()
});

collection1.Entities.Add(camera);
collection1.Systems.Add(new Camera(true));
scene.Collections["camera"] = collection1;


 collection1 = new Collection
{
    // ExecuteParentSystems = false // Not need after tilemap render pipeline rewrite
};
var tilemapEntity = new Entity();
tilemapEntity.AddComponent(new Transform(tilemapEntity)
{
    Scale = new Vector2(2, 2)
});
var tilemap = new Tilemap<Tile>
{
    Material = material,
    ZIndex = -1,
    GridSize = new Vector2(1, 1)
};
tilemap.AddTileToTilemap("coin", new Tile(TextureBuffer.Get("coin")));
tilemap.AddTileToTilemap("bottle", new Tile(TextureBuffer.Get("bottle")));
for (var y = -3; y <= 3; y++)
    for (var x = -3; x <= 3; x++)
        tilemap.SetTile(new Vector2i(x, y), (x + y) % 2 == 0 ? "coin" : "bottle");
tilemapEntity.AddComponent(tilemap);
collection1.Entities.Add(tilemapEntity);
collection1.Systems.Add(new Rotate(true, -0.1f));
var button = new Button();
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

Start();
return;

Transform AddComponent(Collection s, string tex, Vector2 pos, Transform? parent)
{
    var entity = new Entity();

    var t = new Transform(entity, parent)
    {
        Position = pos,
        Rotation = 0,
        Scale = new Vector2(1.3f, 1.3f),
        Center = new Vector2(0, 0)
    };
    entity.AddComponent(t);

    var drawable = new Sprite(TextureBuffer.Get(tex));
    drawable.Scale = new Vector2(1f / drawable.Texture.Width, 1f / drawable.Texture.Height);

    entity.AddComponent(new SpriteRenderData
    {
        Material = material,
        Sprite = drawable,
        ZIndex = 1
    });

    var button = new Button();
    button.OnClick.AddListener(() => Console.WriteLine(tex + " " + t.Position));
    entity.AddComponent(button);
    s.Entities.Add(entity);
    return t;
}

void AddSpriteFromTexture(string texture)
{
    var sprite = new Sprite(TextureBuffer.Get(texture));
    sprite.Scale = new Vector2(1f / sprite.Texture.Width, 1f / sprite.Texture.Height);
    SpriteBuffer.Add(texture, sprite);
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