using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Tilemap;

namespace OmnioFramework.Map;

public class CellMap
{
    public Vector2I StartPoint { get; set; }
    public Vector2I EndPoint { get; set; }
    private Dictionary<ITile, int> TilesBwd { get; set; } = new();
    private List<ITile> TilesFwd { get; set; } = new();
    private Dictionary<Vector2I, int> Map { get; set; } = new();

    public void Clear()
    {
        TilesBwd.Clear();
        TilesFwd.Clear();
        Map.Clear();
    }
    public ITile this[Vector2I position]
    {
        get => TilesFwd[Map[position]];
        set
        {
            if (!TilesBwd.TryGetValue(value, out var index))
            {
                index = TilesFwd.Count;
                TilesBwd[value] = index;
                TilesFwd.Add(value);
            }
            Map[position] = index;
        }
    }

    public bool HasTile(Vector2I position)
    {
        return Map.ContainsKey(position);
    }
    
    
    public interface ITile
    {
        public Tile Tile { get; }
    }
}
