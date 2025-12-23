using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.References;
using IgdrasilEngine.Engine.IO.Serializables;
using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.Math.Boxes;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Structures;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Tilemap;

public class Tilemap<T> : RenderData, IAssetSerializable where T : Tile
{
    [SerializableField] public override Entity? Entity { get; protected set; }

    private FVector2 _gridSize = FVector2.One;
    [SerializableField]
    [ShowInInspector]
    public FVector2 GridSize
    {
        get => _gridSize;
        set {
            _gridSize = value;
            OnGridResize?.Invoke();
        }
    }
    
    private IVector3 _chunkSize = new(64, 64, 64);
    [SerializableField]
    [ShowInInspector]
    public IVector3 ChunkSize
    {
        get => _chunkSize;
        set {
            _chunkSize = value;
            _tilemap.GridSize = ChunkSize;
            _data.GridSize = ChunkSize;
            OnChunkResize?.Invoke();
        }
    }

    [SerializableField, ShowInInspector] public Material? Material { get; set; }
    [SerializableField] private readonly Dictionary<string, int> _tileNames = new();
    [SerializableField] private readonly Dictionary<int, string> _tileMasks = new();
    [SerializableField] private readonly Dictionary<int, T> _tiles = new();
    [SerializableField] private readonly ChunkedDictionary3DI<int> _tilemap = new();
    private readonly ChunkedDictionary3DI<Dictionary<string, object>> _data = new();
    
    private readonly TilemapDrawable<T> _drawable;
    [SerializableField] private FVector3 _boxMin;
    [SerializableField] private FVector3 _boxMax;
    
    
    [SerializableField] public BlendingFactor SourceBlend = BlendingFactor.SrcAlpha;
    [SerializableField] public BlendingFactor DestinationBlend = BlendingFactor.OneMinusSrcAlpha;
    
    public event Action<Tilemap<T>, IVector3, bool>? OnTileChanged;
    public event Action? OnGridResize;
    public event Action? OnChunkResize;

    public Tilemap()
    {
        _boxMin = FVector3.Zero;
        _boxMax = FVector3.Zero;
        _drawable = new TilemapDrawable<T>(this);
    }

    public void AddTileToTilemap(string name, T tile)
    {
        var uid = UID.GenerateInt(_tiles.Keys.Append(0));
        _tiles[uid] = tile;
        _tileNames[name] = uid;
    }
    public void RemoveTileFromTilemap(string name)
    {
        if (!_tileNames.TryGetValue(name, out var tileName)) return;
        _tiles.Remove(tileName);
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
    public string? GetTileName(int tileId) => 
        _tileMasks.TryGetValue(tileId, out var tileName) ? tileName : null;
    public string? GetTileName(IVector3 pos) => 
        _tileMasks.TryGetValue(GetTileID(pos), out var tileName) ? tileName : null;

    public T? GetTile(string tileName)
    {
        return _tiles.GetValueOrDefault(GetTileID(tileName));
    }
    public T? GetTile(int id)
    {
        return _tiles.GetValueOrDefault(id);
    }

    public void SetTile(IVector3 position, string tileName)
    {
        if (!_tileNames.TryGetValue(tileName, out var value)) return;
        SetTile(position, value);
        
    }

    public void SetTile(IVector3 position, int id)
    {
        if (_tilemap.ContainsKey(position))
            RemoveTile(position);

        _tilemap.Add(position, id);
        _data.Add(position, new Dictionary<string, object>());
        OnTileChanged?.Invoke(this, position, true);

        var pos = new FVector2(
            GridSize.X * (position.X - 0.5f),
            GridSize.Y * (position.Y - 0.5f)
        );

        _boxMin.X = MathF.Min(_boxMin.X, pos.X);
        _boxMin.Y = MathF.Min(_boxMin.Y, pos.Y);
        _boxMax.X = MathF.Max(_boxMax.X, pos.X + GridSize.X);
        _boxMax.Y = MathF.Max(_boxMax.Y, pos.Y + GridSize.Y);
    }

    public void RemoveTile(IVector3 position)
    {
        OnTileChanged?.Invoke(this, position, false);
        _tilemap.Remove(position);
        _data.Remove(position);
    }

    public bool HasTile(IVector3 position) => _tilemap.ContainsKey(position);
    public int GetTileID(IVector3 position) => _tilemap.GetValueOrDefault(position);

    public T? GetTile(IVector3 position) => _tiles.GetValueOrDefault(GetTileID(position));

    public Dictionary<string, object>? GetTileData(IVector3 position) => _data.TryGetValue(position, out var data) ? data : null;

    public IEnumerable<IVector3> GetTakenPositions() => _tilemap.Keys;

    public IEnumerable<IVector3> GetTakenPositions(FBox3 view)
    {
          
        return _tilemap.Keys;
    }

    public IVector3? WorldToTilemap(FVector3 worldPosition)
    {
        var mtx = Entity?.GetComponent<Transform>()?.ToMatrix().Inverse;
        if (!mtx.HasValue) return null;
        var pos = mtx.Value * new FVector4(worldPosition);
        return new IVector3(
            (int) float.Round(pos.X / GridSize.X),
            (int) float.Round(pos.Y / GridSize.Y),
            (int) float.Round(pos.Z)
        );
    }
    public FVector2? TilemapToWorld(IVector3 tilePosition)
    {
        var mtx = Entity?.GetComponent<Transform>()?.ToMatrix();
        if (!mtx.HasValue) return null;
        var pos = mtx.Value * new FVector4(
            tilePosition.X * GridSize.X,
            tilePosition.Y * GridSize.Y,
            tilePosition.Z,
            1
        );
        return new FVector2(pos.X, pos.Y);
    }


    protected internal override Material?[] Materials => [Material];

    public override IDrawable GetDrawable() => _drawable;

    public override FBox3 GetDrawableSize() => new(_boxMin, _boxMax);

    void IAssetSerializable.Serialize(BundleDataBlock block, AssetBundle bundle, IDictionary<object, BundleDataBlock> blocks)
    {
        block.References.Add("Data", new ArrayReference(_data.Select(pair => bundle.GenerateReference(
            new KeyValuePair<IVector3, TileData>(pair.Key, new TileData(pair.Value)), blocks)).ToList()));
    }

    void IAssetSerializable.Deserialize(BundleDataBlock block, AssetBundle bundle, IDictionary<Guid, object> objects)
    {
        var dictionary = block.References["Data"].Get(typeof(Dictionary<IVector3, TileData>), 
            guid => bundle.Deserialize(guid, objects)) as Dictionary<IVector3, TileData>;
        foreach (var (key, tileData) in dictionary)
            _data[key] = tileData.Data;
        foreach (var (key, value) in _tileNames)
            _tileMasks[value] = key;
    }

    private class TileData
    {
        public TileData(Dictionary<string, object> data)
        {
            Data = data;
        }

        [SerializableField] public Dictionary<string, object> Data { get; private set; }
    }
}