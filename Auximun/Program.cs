using Auximun;
using IgdrasilEngine.Engine.Components;
using IgdrasilEngine.Engine.Components.Render;
using IgdrasilEngine.Engine.Components.UI;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Events;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Systems;
using IgdrasilEngine.Engine.Systems.UI;
using SFML.Graphics;
using SFML.System;
using SFML.Window;
using static IgdrasilEngine.Engine.IgdrasilEngine;
using Transform = IgdrasilEngine.Engine.Components.Transform;


Initialize(new VideoMode(1280, 720), "Game", Styles.Titlebar | Styles.Close);


TextureBuffer.Add("coin", @"D:\Projects\C#Projects\Auximun\Auximun\coin.png");
TextureBuffer.Add("bottle", @"D:\Projects\C#Projects\Auximun\Auximun\bottle.png");


AddSpriteFromTexture("coin");
AddSpriteFromTexture("bottle");

var scene = new Scene();
scene.Systems.Add(new Renderer());
scene.Systems.Add(new ButtonController());

var collection1 = new Collection();
var transform = AddComponent(collection1, "bottle", new Vector2f(0, 0), null);
collection1.Systems.Add(new Rotate(false));
scene.Collections["next1"] = collection1;
var collection2 = new Collection();
AddComponent(collection2, "coin",new Vector2f(1, 1), null);
collection1.Collections["next"] = collection2;

collection1 = new Collection();
AddComponent(collection1, "coin",new Vector2f(0, 2), transform);
scene.Collections["next2"] = collection1;


collection1 = new Collection();
var camera = new Entity();
camera.AddComponent(new Transform(camera)
{
});
camera.AddComponent(new CameraState()
{
    Context = GetRenderContext()
});

collection1.Entities.Add(camera);
collection1.Systems.Add(new Camera());
scene.Collections["camera"] = collection1;


 collection1 = new Collection
{
    ExecuteParentSystems = false
};
var tilemapEntity = new Entity();
tilemapEntity.AddComponent(new Transform(tilemapEntity)
{
    Scale = new Vector2f(3, 3)
});
var tilemap = new Tilemap
{
    GridSize = new Vector2f(0.6f, 0.6f)
};
tilemap.AddTileToTilemap("coin", "coin");
tilemap.AddTileToTilemap("bottle", "bottle");
for (int y = -3; y <= 3; y++)
for (int x = -3; x <= 3; x++)
    tilemap.SetTile(new Vector2i(x, y), (x + y) % 2 == 0 ? "coin" : "bottle");
tilemapEntity.AddComponent(tilemap);

tilemapEntity.AddComponent(new SpriteRenderData
{
    ZIndex = -1,
    Sprite = default,
    RenderStates = new RenderStates
    {
        Transform = SFML.Graphics.Transform.Identity,
        BlendMode = BlendMode.Alpha
    }
});
collection1.Entities.Add(tilemapEntity);
collection1.Systems.Add(new TilemapRenderer());
scene.Collections["tilemap"] = collection1;


SceneManager.Add("test", scene);

Start();
return;

Transform AddComponent(Collection s, string tex, Vector2f pos, Transform? parent)
{
    var entity = new Entity();

    var t = new Transform(entity, parent)
    {
        Position = pos,
        Rotation = 0,
        Scale = new Vector2f(1.3f, 1.3f),
        RotationCenter = new Vector2f(0.5f, 0.5f)
    };
    entity.AddComponent(t);

    var drawable = new Sprite(TextureBuffer.Get(tex));
    drawable.Scale = new Vector2f(1f / drawable.Texture.Size.X, 1f / drawable.Texture.Size.Y);

    entity.AddComponent(new SpriteRenderData()
    {
        Sprite = drawable,
        RenderStates = new RenderStates
        {
            Transform = SFML.Graphics.Transform.Identity,
            BlendMode = BlendMode.Alpha
        }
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
    sprite.Scale = new Vector2f(1f / sprite.Texture.Size.X, 1f / sprite.Texture.Size.Y);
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