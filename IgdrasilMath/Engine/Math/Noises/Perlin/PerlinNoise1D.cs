using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Math.Noises.Perlin;

public class PerlinNoise1D : INoise<float, float>
{
    [SerializableField, ShowInInspector] public ulong Seed { get; set; } = Random.Shared.NextULong();
    [SerializableField, ShowInInspector] public bool NoCache { get; set; } = true;
    [SerializableField] private readonly Dictionary<int, float> _cellCache = new();

    private float GetCell(int cell)
    {
        if (!NoCache && _cellCache.TryGetValue(cell, out var point))
            return point;

        var vec = new Random(Seed, (ulong)cell).NextBool() ? 1 : -1;
        if (!NoCache) _cellCache[cell] = vec;
        return vec;
    }

    public float Generate(float value)
    {
        var cell = (int)MathF.Floor(value);
        var cell1 = cell + 1;
        var frac = value - cell;
        var fracInv = frac - 1;
        var p0 = GetCell(cell) * frac;
        var p1 = GetCell(cell1) * fracInv;
        return p0 + (p1 - p0) * Curve(frac);
    }

    /// <summary>
    /// Кривая сглаживания для интерполяции
    /// </summary>
    /// <param name="t">Параметр интерполяции</param>
    /// <returns>Значение кривой сглаживания в точке t</returns>
    private static float Curve(float t) => t * t * t * (t * (t * 6 - 15) + 10);
}