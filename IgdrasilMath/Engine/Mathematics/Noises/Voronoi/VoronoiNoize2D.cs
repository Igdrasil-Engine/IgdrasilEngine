using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Boxes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Mathematics.Noises.Voronoi;

public class VoronoiNoize2D(int pointsPerSquare = 10) : INoise<FVector2, float>
{
    [SerializableField, ShowInInspector] public ulong Seed { get; set; } = Random.Shared.NextULong();
    [SerializableField, ShowInInspector] public bool NoCache { get; set; } = false;
    [SerializableField] private readonly Dictionary<IVector2, FVector2[]> _cellCache = new();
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

    private FVector2[] GetCellPoints(IVector2 cell, float size)
    {
        if (!NoCache && _cellCache.TryGetValue(cell, out var points))
            return points;

        var random =  new Random(Seed, cell.GetHash());
        points = new FVector2[pointsPerSquare];

        for (var i = 0; i < points.Length; i++)
        {
            points[i] = new FVector2(
                (cell.X + random.NextFloat()) * size,
                (cell.Y + random.NextFloat()) * size
            );
        }

        if (!NoCache) _cellCache[cell] = points;
        return points;
    }

    public float Generate(FVector2 value)
    {
        var size = MathF.Sqrt((float)pointsPerSquare / PointsPerUnit);
        var cellX = (int)MathF.Floor(value.X / size);
        var cellY = (int)MathF.Floor(value.Y / size);
        PriorityQueue<IVector2, float> cells = new();
        for (var x = -1; x <= 1; x++)
        for (var y = -1; y <= 1; y++)
        {
            var cell = new IVector2(cellX + x, cellY + y);
            cells.Enqueue(cell, FBox2.DistanceSquared(
                new FBox2(
                    cell.X * size, cell.Y * size,
                    (cell.X + 1) * size, (cell.Y + 1) * size
                ), value
            ));
        }

        var nearestDistanceSquared = float.MaxValue;
        while (cells.TryDequeue(out var cell, out var distance))
        {
            if (distance > nearestDistanceSquared) break;
            foreach (var point in GetCellPoints(cell, size)) {
                var dst = FVector2.DistanceSquared(point, value);
                if (dst > nearestDistanceSquared) continue;
                nearestDistanceSquared = dst;
            }
        }
        return MathF.Sqrt(nearestDistanceSquared * PointsPerUnit / 2);
    }
}