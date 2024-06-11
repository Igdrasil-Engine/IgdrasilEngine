using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.IO.Containing;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Utils;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Tilemap;

public class Tilemap<T> : DrawableData where T : Tile
{
    [SerializableField] [EditInInspector] public Vector2 GridSize = new(1, 1);
    
    [SerializableField] private readonly Dictionary<string, int> _tileNames = new();
    [SerializableField] private readonly Dictionary<int, T> _tiles = new();
    [SerializableField] private readonly Dictionary<Vector2i, int> _tilemap = new();
    
    private readonly TilemapDrawable<T> _drawable;
    [SerializableField] private Vector2 _boxMin;
    [SerializableField] private Vector2 _boxMax;

    public Tilemap()
    {
        _boxMin = new Vector2(0, 0);
        _boxMax = new Vector2(0, 0);
        _drawable = new TilemapDrawable<T>(this);
    }

    public void AddTileToTilemap(string name, T tile)
    {
        var uid = UID.Generate(_tiles.Keys.GetEnumerator());
        _tiles[uid] = tile;
        _tileNames[name] = uid;
    }
    public void RemoveTileFromTilemap(string name)
    {
        if (!_tileNames.ContainsKey(name)) return;
        _tiles.Remove(_tileNames[name]);
        _tileNames.Remove(name);
    }

    public bool HasTileInTilemap(string tileName)
    {
        return _tileNames.ContainsKey(tileName);
    }
    public int GetTileID(string tileName)
    {
        return _tileNames.GetValueOrDefault(tileName);
    }
    public Tile? GetTile(string tileName)
    {
        return _tiles.GetValueOrDefault(GetTileID(tileName));
    }
    public Tile? GetTile(int id)
    {
        return _tiles.GetValueOrDefault(id);
    }

    public void SetTile(Vector2i position, string tileName)
    {
        if (!_tileNames.ContainsKey(tileName)) return;
        _tilemap[position] = _tileNames[tileName];
        var pos = new Vector2(
            GridSize.X * (position.X - 0.5f),
            GridSize.Y * (position.Y - 0.5f)
        );
        
        _boxMin.X = MathF.Min(_boxMin.X, pos.X);
        _boxMin.Y = MathF.Min(_boxMin.Y, pos.Y);
        _boxMax.X = MathF.Max(_boxMax.X, pos.X + GridSize.X);
        _boxMax.Y = MathF.Max(_boxMax.Y, pos.Y + GridSize.Y);
    }
    public void SetTile(Vector2i position, int id)
    {
        _tilemap[position] = id;
    }
    public void RemoveTile(Vector2i position)
    {
        _tilemap.Remove(position);
    }
    public bool HasTile(Vector2i position)
    {
        return _tilemap.ContainsKey(position);
    }
    public int GetTileID(Vector2i position)
    {
        return _tilemap.GetValueOrDefault(position);
    }
    public T? GetTile(Vector2i position)
    {
        return _tiles.GetValueOrDefault(GetTileID(position));
    }

    public IEnumerator<Vector2i> GetTakenPositions()
    {
        return _tilemap.Keys.GetEnumerator();
    }

    
    public override IDrawable GetDrawable()
    {
        return _drawable;
    }

    public override Box2 GetDrawableSize()
    {
        return new Box2(_boxMin, _boxMax);
    }

    public override Content Serialize(Container container)
    {
        return container.SerializeClass(this, GUID);
        // var content = new Content(GetType(), GUID);
        //
        // return content;
    }

    public override object Deserialize(Content data, Container container)
    {
        throw new NotImplementedException();
    }
}