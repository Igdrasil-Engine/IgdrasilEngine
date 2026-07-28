using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Mathematics.Noises.Perlin;

public class PerlinNoise2D : INoise<FVector2, float>
{
    [SerializableField, ShowInInspector] public ulong Seed { get; set; } = Random.Shared.NextULong();
    [SerializableField, ShowInInspector] public bool NoCache { get; set; } = true;
    [SerializableField] private readonly Dictionary<IVector2, FVector2> _cellCache = new();

    private FVector2 GetCell(IVector2 cell)
    {
        if (!NoCache && _cellCache.TryGetValue(cell, out var point))
            return point;

        var random =  new Random(Seed, cell.GetHash());
        var vec = new FVector2(random.NextFloat() - 0.5f, random.NextFloat() - 0.5f).Normalized;
        if (!NoCache) _cellCache[cell] = vec;
        return vec;
    }

    public float Generate(FVector2 value)
    {
        var cellX = (int)MathF.Floor(value.X);
        var cellY = (int)MathF.Floor(value.Y);
        var cellX1 = cellX + 1;
        var cellY1 = cellY + 1;
        var fracX = value.X - cellX;
        var fracY = value.Y - cellY;
        var fracInvX = fracX - 1;
        var fracInvY = fracY - 1;
        var p00 = FVector2.Dot(GetCell(new IVector2(cellX, cellY)), new FVector2(fracX, fracY));
        var p10 = FVector2.Dot(GetCell(new IVector2(cellX1, cellY)), new FVector2(fracInvX, fracY));
        var p01 = FVector2.Dot(GetCell(new IVector2(cellX, cellY1)), new FVector2(fracX, fracInvY));
        var p11 = FVector2.Dot(GetCell(new IVector2(cellX1, cellY1)), new FVector2(fracInvX, fracInvY));
        var p0 = p00 + (p01 - p00) * Curve(fracY);
        var p1 = p10 + (p11 - p10) * Curve(fracY);
        return p0 + (p1 - p0) * Curve(fracX);
        
    }

    /// <summary>
    /// Кривая сглаживания для интерполяции
    /// </summary>
    /// <param name="t">Параметр интерполяции</param>
    /// <returns>Значение кривой сглаживания в точке t</returns>
    private static float Curve(float t) => t * t * t * (t * (t * 6 - 15) + 10);
}