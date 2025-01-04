using System.Numerics;
using System.Runtime.CompilerServices;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Math.Noises.Perlin;

public class GradientNoise3D : INoise<Vector3, Vector3>
{
    [SerializableField, ShowInInspector] private readonly ulong _seed;

    public GradientNoise3D(ulong seed)
    {
        _seed = seed;
    }

    public Vector3 Generate(Vector3 value)
    {
        var cx = (int) value.X;
        var cy = (int) value.Y;
        var cz = (int) value.Z;

        var fx = value.X - cx;
        var fy = value.Y - cy;
        var fz = value.Z - cz;

        var p000 = new Random(_seed, (ulong) HashCode.Combine(cx, cy, cz)).NextFloat();
        var p100 = new Random(_seed, (ulong) HashCode.Combine(cx + 1, cy, cz)).NextFloat();
        var p010 = new Random(_seed, (ulong) HashCode.Combine(cx, cy + 1, cz)).NextFloat();
        var p110 = new Random(_seed, (ulong) HashCode.Combine(cx + 1, cy + 1, cz)).NextFloat();
        var p001 = new Random(_seed, (ulong) HashCode.Combine(cx, cy, cz + 1)).NextFloat();
        var p101 = new Random(_seed, (ulong) HashCode.Combine(cx + 1, cy, cz + 1)).NextFloat();
        var p011 = new Random(_seed, (ulong) HashCode.Combine(cx, cy + 1, cz + 1)).NextFloat();
        var p111 = new Random(_seed, (ulong) HashCode.Combine(cx + 1, cy + 1, cz + 1)).NextFloat();

        var p00 = p000 + (p001 - p000) * Curve(fz);
        var p10 = p100 + (p101 - p100) * Curve(fz);
        var p01 = p010 + (p011 - p010) * Curve(fz);
        var p11 = p110 + (p111 - p110) * Curve(fz);
        
        var p0 = p00 + (p01 - p00) * Curve(fy);
        var p1 = p10 + (p11 - p10) * Curve(fy);
        var dx = (p1 - p0) * CurveDer(fx);
        
        p0 = p00 + (p10 - p00) * Curve(fx);
        p1 = p01 + (p11 - p01) * Curve(fx);
        var dy = (p1 - p0) * CurveDer(fy);
        
        
        p00 = p000 + (p100 - p000) * Curve(fx);
        p10 = p010 + (p110 - p010) * Curve(fx);
        p01 = p001 + (p101 - p001) * Curve(fx);
        p11 = p011 + (p111 - p011) * Curve(fx);
        
        p0 = p00 + (p10 - p00) * Curve(fy);
        p1 = p01 + (p11 - p01) * Curve(fy);
        var dz = (p1 - p0) * CurveDer(fz);
        return new Vector3(dx, dy, dz);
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