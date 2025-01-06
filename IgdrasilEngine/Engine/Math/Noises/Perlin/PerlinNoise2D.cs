using System.Numerics;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Math.Noises.Perlin;

public class PerlinNoise2D : INoise<Vector2, float>
{
    [SerializableField, ShowInInspector] private readonly ulong _seed;

    public PerlinNoise2D(ulong seed)
    {
        _seed = seed;
    }

    public float Generate(Vector2 value)
    {
        var cx = (int) value.X;
        var cy = (int) value.Y;

        var fx = value.X - cx;
        var fy = value.Y - cy;

        var p00 = new Random(_seed, (ulong) HashCode.Combine(cx, cy)).NextFloat();
        var p10 = new Random(_seed, (ulong) HashCode.Combine(cx + 1, cy)).NextFloat();
        var p01 = new Random(_seed, (ulong) HashCode.Combine(cx, cy + 1)).NextFloat();
        var p11 = new Random(_seed, (ulong) HashCode.Combine(cx + 1, cy + 1)).NextFloat();

        var p0 = p00 + (p01 - p00) * Curve(fy);
        var p1 = p10 + (p11 - p10) * Curve(fy);
        return p0 + (p1 - p0) * Curve(fx);
    }

    private static float Curve(float t)
    {
        return t * t * (3 - 2 * t);
    }
}