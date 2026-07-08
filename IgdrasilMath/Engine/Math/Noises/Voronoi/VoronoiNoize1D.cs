using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Boxes;
using IgdrasilEngine.Engine.Math.Vectors;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Math.Noises.Voronoi;

public class VoronoiNoize1D(int pointsPerSquare = 10) : INoise<float, float>
{
    [SerializableField, ShowInInspector] public ulong Seed { get; set; } = Random.Shared.NextULong();
    [SerializableField, ShowInInspector] public bool NoCache { get; set; } = false;
    [SerializableField] private readonly Dictionary<float, float[]> _cellCache = new();
    [SerializableField, ShowInInspector] private int _pointsPerUnit = 100;
    public int PointsPerUnit
    {
        get => _pointsPerUnit;
        set
        {
            _pointsPerUnit = value;
            _cellCache.Clear();
        }
    }

    private float[] GetCellPoints(int cell, float size)
    {
        if (!NoCache && _cellCache.TryGetValue(cell, out var points))
            return points;

        var random =  new Random(Seed, (ulong)cell);
        points = new float[pointsPerSquare];

        for (var i = 0; i < points.Length; i++)
            points[i] = (cell + random.NextFloat()) * size;
        
        if (!NoCache) _cellCache[cell] = points;
        return points;
    }

    public float Generate(float value)
    {
        var size = MathF.Sqrt((float)pointsPerSquare / PointsPerUnit);
        var cell = (int)MathF.Floor(value / size);
        PriorityQueue<int, float> cells = new();
        for (var x = -1; x <= 1; x++)
            cells.Enqueue(cell + x, float.Max(
                float.Abs(value - (cell + x + 0.5f) * size) - size * 0.5f, 0
            ));
        

        var nearestDistance = float.MaxValue;
        while (cells.TryDequeue(out var c, out var distance))
        {
            if (distance > nearestDistance) break;
            foreach (var point in GetCellPoints(c, size)) {
                var dst = point - value;
                if (dst > nearestDistance) continue;
                nearestDistance = dst;
            }
        }
        return nearestDistance * MathF.Sqrt(PointsPerUnit);
    }
}