using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Core.ECS;
using IgdrasilEngine.Engine.Utils;
using SFML.System;

namespace IgdrasilEngine.Engine.Components;

public class Tilemap : Component
{
    [EditInInspector] public Vector2f GridSize = new(1, 1);
    
    private readonly Dictionary<string, int> _tileNames = new();
    private readonly Dictionary<int, string> _tiles = new();
    private readonly Dictionary<Vector2i, int> _tilemap = new();

    public void AddTileToTilemap(string name, string texture)
    {
        var uid = UID.Generate(_tiles.Keys.GetEnumerator());
        _tiles[uid] = texture;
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

    public void SetTile(Vector2i position, string tileName)
    {
        if (!_tileNames.ContainsKey(tileName)) return;
        _tilemap[position] = _tileNames[tileName];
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
    public int GetTile(Vector2i position)
    {
        return _tilemap.GetValueOrDefault(position);
    }
    public string? GetTileTexture(Vector2i position)
    {
        return HasTile(position) ? _tiles.GetValueOrDefault(GetTile(position)) : null;
    }

    public IEnumerator<Vector2i> GetTakenPositions()
    {
        return _tilemap.Keys.GetEnumerator();
    }
}