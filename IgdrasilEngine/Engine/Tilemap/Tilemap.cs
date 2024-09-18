using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.ECS.Events;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Utils;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Tilemap;

public class Tilemap<T> : RenderData where T : Tile
{
    public override Entity? Entity { get; internal set; }
    [SerializableField] [EditInInspector] public Vector2 GridSize = new(1, 1);
    
    [SerializableField] private readonly Dictionary<string, int> _tileNames = new();
    [SerializableField] private readonly Dictionary<int, T> _tiles = new();
    [SerializableField] private readonly Dictionary<Vector2I, int> _tilemap = new();
    [SerializableField] private readonly Dictionary<Vector2I, Dictionary<string, object>> _data = new();
    
    private readonly TilemapDrawable<T> _drawable;
    [SerializableField] private Vector2 _boxMin;
    [SerializableField] private Vector2 _boxMax;
    
    
    [SerializableField] public BlendingFactor SourceBlend = BlendingFactor.SrcAlpha;
    [SerializableField] public BlendingFactor DestinationBlend = BlendingFactor.OneMinusSrcAlpha;
    
    [SerializableField] public Event<Tilemap<T>, Vector2I, bool> OnTileChanged = new();
    [SerializableField] public Event OnGridResize = new();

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
    public T? GetTile(string tileName)
    {
        return _tiles.GetValueOrDefault(GetTileID(tileName));
    }
    public T? GetTile(int id)
    {
        return _tiles.GetValueOrDefault(id);
    }

    public void SetTile(Vector2I position, string tileName)
    {
        if (!_tileNames.TryGetValue(tileName, out var value)) return;
        SetTile(position, value);
        
    }
    public void SetTile(Vector2I position, int id)
    {
        if (_tilemap.ContainsKey(position))
            RemoveTile(position);
        
        _tilemap.Add(position, id);
        _data.Add(position, new Dictionary<string, object>());
        OnTileChanged.Invoke(this, position, true);
        
        var pos = new Vector2(
            GridSize.X * (position.X - 0.5f),
            GridSize.Y * (position.Y - 0.5f)
        );
        
        _boxMin.X = MathF.Min(_boxMin.X, pos.X);
        _boxMin.Y = MathF.Min(_boxMin.Y, pos.Y);
        _boxMax.X = MathF.Max(_boxMax.X, pos.X + GridSize.X);
        _boxMax.Y = MathF.Max(_boxMax.Y, pos.Y + GridSize.Y);
    }
    public void RemoveTile(Vector2I position)
    {
        OnTileChanged.Invoke(this, position, false);
        _tilemap.Remove(position);
        _data.Remove(position);
    }
    public bool HasTile(Vector2I position)
    {
        return _tilemap.ContainsKey(position);
    }
    public int GetTileID(Vector2I position)
    {
        return _tilemap.GetValueOrDefault(position);
    }
    public T? GetTile(Vector2I position)
    {
        return _tiles.GetValueOrDefault(GetTileID(position));
    }
    public Dictionary<string, object>? GetTileData(Vector2I position)
    {
        return _data.TryGetValue(position, out var data) ? data : null;
    }

    public IEnumerable<Vector2I> GetTakenPositions()
    {
        return _tilemap.Keys;
    }

    
    public override IDrawable GetDrawable()
    {
        return _drawable;
    }

    public override Box2 GetDrawableSize()
    {
        return new Box2(_boxMin, _boxMax);
    }

}