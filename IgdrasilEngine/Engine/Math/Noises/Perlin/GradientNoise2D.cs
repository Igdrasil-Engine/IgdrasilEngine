using System.Numerics;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Math.Noises.Perlin;

public class GradientNoise2D : INoise<Vector2, Vector2>
{
    [SerializableField, ShowInInspector] private readonly ulong _seed;

    public GradientNoise2D(ulong seed)
    {
        _seed = seed;
    }

    public Vector2 Generate(Vector2 value)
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
        var dx = (p1 - p0) * CurveDer(fx);
        
        p0 = p00 + (p10 - p00) * Curve(fx);
        p1 = p01 + (p11 - p01) * Curve(fx);
        var dy = (p1 - p0) * CurveDer(fy);
        
        return new Vector2(dx, dy);
    }

    private static float Curve(float t)
    {
        return t * t * (3 - 2 * t);
    }
    private static float CurveDer(float t)
    {
        return 6 * t * (1 - t);
    }
}