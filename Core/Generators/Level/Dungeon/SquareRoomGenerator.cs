using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Tilemap;
using OmnioFramework.Generators;
using OmnioFramework.Map;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace Core.Generators.Level.Dungeon;

public class SquareRoomGenerator : ICellMapGenerator
{
    private CellMap.ITile[] _tiles;

    public SquareRoomGenerator()
    {
        _tiles = new CellMap.ITile[16];
        for (var i = 0; i < _tiles.Length; i++)
            _tiles[i] = new SimpleTile(new Tile($"tile_{i:b4}"));
    }

    private const int CorridorLength = 5;
    private const int CorridorWidth = 3;
    private const int RoomSize = 7;
    private const int Half = RoomSize / 2;
    private readonly List<Vector2I> _rooms = new();
    private readonly List<(Vector2I, Vector2I)> _roomVariants = new();
    public void Generate(CellMap map, GeneratorProperties properties)
    {
        Random rand = new(properties.Seed);
        map.StartPoint = new Vector2I(0, 0);
        _roomVariants.Add((map.StartPoint, map.StartPoint));

        for (var i = 0; i < properties.MapSize + 2; i++)
        {
            var index = rand.NextInt() % _roomVariants.Count;
            var (pos, prev) = _roomVariants[index];
            _roomVariants.RemoveAt(index);
            BuildRoom(map, pos);
            _rooms.Add(pos);
            if (pos != prev) 
                BuildCorridor(map, pos, prev);

            for (var j = 0; j < 4; j++)
                _roomVariants.Add((
                    pos + new Vector2I(((j << 1) & 2) - 1, (j & 2) - 1) * (RoomSize + CorridorLength), 
                    pos));
        }
        _rooms.Clear();
        _roomVariants.Clear();
    }

    private void BuildCorridor(CellMap map, Vector2I from, Vector2I to)
    {
        
    }

    private void FixTilePlacement(CellMap map, Vector2I pos)
    {
        
    }

    private void BuildRoom(CellMap map, Vector2I position)
    {
        for (var y = 0; y < RoomSize; y++)
        for (var x = 0; x < RoomSize; x++)
        {
            var index = 0;
            if (x == 0) index |= 0b1010;
            else if (x == RoomSize - 1) index |= 0b0101;
            if (y == 0) index |= 0b1100;
            else if (y == RoomSize - 1) index |= 0b0011;
            map[position + new Vector2I(x - Half, y - Half)] = _tiles[index];
        }
    }

    private class SimpleTile : CellMap.ITile
    {
        public SimpleTile(Tile tile)
        {
            Tile = tile;
        }

        public Tile Tile { get; }
    }
}