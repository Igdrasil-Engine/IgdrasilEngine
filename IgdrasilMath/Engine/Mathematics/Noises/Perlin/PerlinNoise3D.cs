using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Mathematics.Noises.Perlin;

public class PerlinNoise3D : INoise<FVector3, float>
{
    [SerializableField, ShowInInspector] public ulong Seed { get; set; } = Random.Shared.NextULong();
    [SerializableField, ShowInInspector] public bool NoCache { get; set; } = true;
    [SerializableField] private readonly Dictionary<IVector3, FVector3> _cellCache = new();

    private FVector3 GetCell(IVector3 cell)
    {
        if (!NoCache && _cellCache.TryGetValue(cell, out var point))
            return point;

        var random = new Random(Seed, cell.GetHash());
        var vec = new FVector3(random.NextFloat() - 0.5f, random.NextFloat() - 0.5f, random.NextFloat() - 0.5f).Normalized;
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
        var fracInvX = fracX - 1;
        var fracInvY = fracY - 1;
        var fracInvZ = fracZ - 1;
        var p000 = FVector3.Dot(GetCell(new IVector3(cellX, cellY, cellZ)), new FVector3(fracX, fracY, fracZ));
        var p100 = FVector3.Dot(GetCell(new IVector3(cellX1, cellY, cellZ)), new FVector3(fracInvX, fracY, fracZ));
        var p010 = FVector3.Dot(GetCell(new IVector3(cellX, cellY1, cellZ)), new FVector3(fracX, fracInvY, fracZ));
        var p110 = FVector3.Dot(GetCell(new IVector3(cellX1, cellY1, cellZ)), new FVector3(fracInvX, fracInvY, fracZ));
        var p001 = FVector3.Dot(GetCell(new IVector3(cellX, cellY, cellZ1)), new FVector3(fracX, fracY, fracInvZ));
        var p101 = FVector3.Dot(GetCell(new IVector3(cellX1, cellY, cellZ1)), new FVector3(fracInvX, fracY, fracInvZ));
        var p011 = FVector3.Dot(GetCell(new IVector3(cellX, cellY1, cellZ1)), new FVector3(fracX, fracInvY, fracInvZ));
        var p111 = FVector3.Dot(GetCell(new IVector3(cellX1, cellY1, cellZ1)), new FVector3(fracInvX, fracInvY, fracInvZ));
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
    private static float Curve(float t) => t * t * t * (t * (t * 6 - 15) + 10);
}
