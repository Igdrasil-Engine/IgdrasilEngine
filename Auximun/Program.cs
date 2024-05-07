using Auximun;
using IgdrasilEngine.Engine.Components;
using IgdrasilEngine.Engine.Components.Render;
using IgdrasilEngine.Engine.Core.ECS;
using IgdrasilEngine.Engine.Core.Graphics;
using IgdrasilEngine.Engine.Core.SceneManagement;
using IgdrasilEngine.Engine.Systems;
using SFML.Graphics;
using SFML.System;
using SFML.Window;
using static IgdrasilEngine.Engine.IgdrasilEngine;
using Transform = IgdrasilEngine.Engine.Components.Transform;


Initialize(new VideoMode(1280, 720), "Game", Styles.Titlebar | Styles.Close);


TextureBuffer.Add("coin", @"D:\Projects\C#Projects\Auximun\Auximun\coin.png");
TextureBuffer.Add("bottle", @"D:\Projects\C#Projects\Auximun\Auximun\bottle.png");


AddSpritefromTexture("coin");
AddSpritefromTexture("bottle");

var scene = new Scene();
scene.Systems.Add(new Renderer());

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
camera.AddComponent(new Transform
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
tilemapEntity.AddComponent(new Transform());
var tilemap = new Tilemap
{
    GridSize = new Vector2f(0.5f, 0.5f)
};
tilemap.AddTileToTilemap("coin", "coin");
tilemap.AddTileToTilemap("bottle", "bottle");
for (int y = -3; y <= 3; y++)
for (int x = -3; x <= 3; x++)
    tilemap.SetTile(new Vector2i(x, y), (x + y) % 2 == 0 ? "coin" : "bottle");
tilemapEntity.AddComponent(tilemap);

tilemapEntity.AddComponent(new DrawableData
{
    Drawable = default,
    RenderStates = new RenderStates
    {
        Transform = SFML.Graphics.Transform.Identity,
        BlendMode = BlendMode.Alpha
    }
});
collection1.Entities.Add(tilemapEntity);
collection1.Systems.Add(new TilemapRenderer());
scene.Collections["tilemap"] = collection1;

// TODO: Z index

SceneManager.Add("test", scene);

Start();
return;

Transform AddComponent(Collection s, string tex, Vector2f pos, Transform? parent)
{
    var coin = new Entity();

    var t = new Transform(parent)
    {
        Position = pos,
        Rotation = 0,
        Scale = new Vector2f(1.3f, 1.3f),
        RotationCenter = new Vector2f(0.5f, 0.5f)
    };
    coin.AddComponent(t);

    var drawable = new Sprite(TextureBuffer.Get(tex));
    drawable.Scale = new Vector2f(1f / drawable.Texture.Size.X, 1f / drawable.Texture.Size.Y);

    coin.AddComponent(new DrawableData
    {
        Drawable = drawable,
        RenderStates = new RenderStates
        {
            Transform = SFML.Graphics.Transform.Identity,
            BlendMode = BlendMode.Alpha
        }
    });
    s.Entities.Add(coin);
    return t;
}

void AddSpritefromTexture(string texture)
{
    var sprite = new Sprite(TextureBuffer.Get(texture));
    sprite.Scale = new Vector2f(1f / sprite.Texture.Size.X, 1f / sprite.Texture.Size.Y);
    SpriteBuffer.Add(texture, sprite);
}
