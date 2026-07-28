using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Mathematics.Noises.Linear;

public class LinearNoise2D : INoise<FVector2, float>
{
    [SerializableField, ShowInInspector] public ulong Seed { get; set; } = Random.Shared.NextULong();
    [SerializableField, ShowInInspector] public bool NoCache { get; set; } = true;
    [SerializableField] private readonly Dictionary<IVector2, float> _cellCache = new();

    private float GetCell(IVector2 cell)
    {
        if (!NoCache && _cellCache.TryGetValue(cell, out var point))
            return point;

        var vec = new Random(Seed, cell.GetHash()).NextFloat();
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
        var p00 = GetCell(new IVector2(cellX, cellY));
        var p10 = GetCell(new IVector2(cellX1, cellY));
        var p01 = GetCell(new IVector2(cellX, cellY1));
        var p11 = GetCell(new IVector2(cellX1, cellY1));
        var p0 = p00 + (p01 - p00) * Curve(fracY);
        var p1 = p10 + (p11 - p10) * Curve(fracY);
        return p0 + (p1 - p0) * Curve(fracX);
        
    }
    /// <summary>
    /// Кривая сглаживания для интерполяции
    /// </summary>
    /// <param name="t">Параметр интерполяции</param>
    /// <returns>Значение кривой сглаживания в точке t</returns>
    private static float Curve(float t) => t * t * (3 - 2 * t);
}