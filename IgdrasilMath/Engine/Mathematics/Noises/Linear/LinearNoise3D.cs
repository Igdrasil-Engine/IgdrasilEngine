using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Mathematics.Noises.Linear;

public class LinearNoise3D : INoise<FVector3, float>
{
    [SerializableField, ShowInInspector] public ulong Seed { get; set; } = Random.Shared.NextULong();
    [SerializableField, ShowInInspector] public bool NoCache { get; set; } = true;
    [SerializableField] private readonly Dictionary<IVector3, float> _cellCache = new();

    private float GetCell(IVector3 cell)
    {
        if (!NoCache && _cellCache.TryGetValue(cell, out var point))
            return point;

        var vec = new Random(Seed, cell.GetHash()).NextFloat();
        if (!NoCache) _cellCache[cell] = vec;
        return vec;
    }

    public float Generate(FVector3 value)
    {
        var cellX = (int)MathF.Floor(value.X);
        var cellY = (int)MathF.Floor(value.Y);
        var cellZ = (int)MathF.Floor(value.Z);
        var cellX1 = cellX + 1;
        var cellY1 = cellY + 1;
        var cellZ1 = cellZ + 1;
        var fracX = value.X - cellX;
        var fracY = value.Y - cellY;
        var fracZ = value.Z - cellZ;
        var p000 = GetCell(new IVector3(cellX, cellY, cellZ));
        var p100 = GetCell(new IVector3(cellX1, cellY, cellZ));
        var p010 = GetCell(new IVector3(cellX, cellY1, cellZ));
        var p110 = GetCell(new IVector3(cellX1, cellY1, cellZ));
        var p001 = GetCell(new IVector3(cellX, cellY, cellZ1));
        var p101 = GetCell(new IVector3(cellX1, cellY, cellZ1));
        var p011 = GetCell(new IVector3(cellX, cellY1, cellZ1));
        var p111 = GetCell(new IVector3(cellX1, cellY1, cellZ1));
        var p00 = p000 + (p001 - p000) * Curve(fracZ);
        var p10 = p100 + (p101 - p100) * Curve(fracZ);
        var p01 = p010 + (p011 - p010) * Curve(fracZ);
        var p11 = p110 + (p111 - p110) * Curve(fracZ);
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