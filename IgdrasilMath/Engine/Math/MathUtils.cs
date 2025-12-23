using IgdrasilEngine.Engine.Math.Boxes;
using IgdrasilEngine.Engine.Math.Lines;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math;

public static class MathUtils
{
    public static float Lerp(float a, float b, float t)
    {
        return a + (b - a) * t;
    }
    public static double Lerp(double a, double b, double t)
    {
        return a + (b - a) * t;
    }
    public static float InverseLerp(float a, float b, float x)
    {
        var dst = b - a;
        if (dst == 0) return 0;
        return (x - a) / dst;
    }
    public static double InverseLerp(double a, double b, double x)
    {
        var dst = b - a;
        if (dst == 0) return 0;
        return (x - a) / dst;
    }
    public static float Clamp(this float value, float min, float max)
    {
        return MathF.Min(max, MathF.Max(min, value));
    }
    public static double Clamp(this double value, double min, double max)
    {
        return System.Math.Min(max, System.Math.Max(min, value));
    }

    public static FVector2 Reflect(this FVector2 vector, FVector2 normal)
    {
        var normalLength = 2 * FVector2.Dot(normal, vector) / normal.LengthSquared;
        return vector - normal * normalLength;
    }
    public static FVector3 Reflect(this FVector3 vector, FVector3 normal)
    {
        var normalLength = 2 * FVector3.Dot(normal, vector) / normal.LengthSquared;
        return vector - normal * normalLength;
    }
    public static float[]? Intersection(FLine2 line, FVector2 size, FMatrix3x3 transform)
    {
        var delta = line.End - line.Start;
        var rd = new FVector2(transform * new FVector3(delta, 0));
        var ro = new FVector2(transform * new FVector3(line.Start));

        var m = FVector2.One / rd;
        var s = new FVector2(
            rd.X < 0.0 ? 1 : -1,
            rd.Y < 0.0 ? 1 : -1
        );
        var halfSize = s * size * 0.5f;
        var t1 = m * (-ro + halfSize);
        var t2 = m * (-ro - halfSize);

        var tN = MathF.Max(t1.X, t1.Y);
        var tF = MathF.Min(t2.X, t2.Y);

        if (tN > tF || tF < 0 || tN > 1) return null;
        
        return tN < 0 ? [tF] : tF > 1 ? [tN] : [tN, tF];
    }
    public static float[]? Intersection(FLine2 line, FBox2 aabb)
    {
        var delta = line.End - line.Start;
        var ro = line.Start - aabb.Center;

        var m = FVector2.One / delta;
        var s = new FVector2(
            delta.X < 0.0 ? 1 : -1,
            delta.Y < 0.0 ? 1 : -1
        );
        var halfSize = s * aabb.HalfSize;
        var t1 = m * (-ro + halfSize);
        var t2 = m * (-ro - halfSize);

        var tN = MathF.Max(t1.X, t1.Y);
        var tF = MathF.Min(t2.X, t2.Y);

        if (tN > tF || tF < 0 || tN > 1) return null;
        
        return tN < 0 ? new[] { tF } : tF > 1 ? new []{ tN } : new[] { tN, tF };
    }
    public static float[]? Intersection(FLine3 line, FBox3 aabb)
    {
        var delta = line.End - line.Start;
        var ro = line.Start - aabb.Center;

        var m = FVector3.One / delta;
        var s = new FVector3(
            delta.X < 0.0 ? 1 : -1,
            delta.Y < 0.0 ? 1 : -1,
            delta.Z < 0.0 ? 1 : -1
        );
        var halfSize = s * aabb.HalfSize;
        var t1 = m * (-ro + halfSize);
        var t2 = m * (-ro - halfSize);

        var tN = MathF.Max(t1.X, MathF.Max(t1.Y, t1.Z));
        var tF = MathF.Min(t2.X, MathF.Min(t2.Y, t2.Z));

        if (tN > tF || tF < 0 || tN > 1) return null;
        
        return tN < 0 ? [tF] : tF > 1 ? [tN] : [tN, tF];
    }
    public static float[]? Intersection(FLine3 line, FBox3 aabb, FMatrix4x4 transform)
    {
        var delta = line.End - line.Start;
        var rd = new FVector3(transform * new FVector4(delta, 0));
        var ro = new FVector3(transform * new FVector4(line.Start));

        var m = FVector3.One / delta;
        var s = new FVector3(
            delta.X < 0.0 ? 1 : -1,
            delta.Y < 0.0 ? 1 : -1,
            delta.Z < 0.0 ? 1 : -1
        );
        var halfSize = s * aabb.HalfSize;
        var t1 = m * (-ro + halfSize);
        var t2 = m * (-ro - halfSize);

        var tN = MathF.Max(t1.X, MathF.Max(t1.Y, t1.Z));
        var tF = MathF.Min(t2.X, MathF.Min(t2.Y, t2.Z));

        if (tN > tF || tF < 0 || tN > 1) return null;
        
        return tN < 0 ? [tF] : tF > 1 ? [tN] : [tN, tF];
    }
    
    public static float[]? Intersection(FRay2 ray, FVector2 size, FMatrix3x3 transform)
    {
        var rd = new FVector2(transform * new FVector3(ray.Direction, 0));
        var ro = new FVector2(transform * new FVector3(ray.Origin));

        var m = FVector2.One / rd;
        var s = new FVector2(
            rd.X < 0.0 ? 1 : -1,
            rd.Y < 0.0 ? 1 : -1
        );
        var halfSize = s * size * 0.5f;
        var t1 = m * (-ro + halfSize);
        var t2 = m * (-ro - halfSize);

        var tN = MathF.Max(t1.X, t1.Y);
        var tF = MathF.Min(t2.X, t2.Y);

        if (tN > tF || tF < 0) return null;

        return tN < 0 ? new[] { tF } : new[] { tN, tF };
    }
    public static float[]? Intersection(FRay2 ray, FBox2 aabb)
    {
        var ro = ray.Origin - aabb.Center;

        var m = FVector2.One / ray.Direction;
        var s = new FVector2(
            ray.Direction.X < 0.0 ? 1 : -1,
            ray.Direction.Y < 0.0 ? 1 : -1
        );
        
        var halfSize = s * aabb.HalfSize;
        var t1 = m * (-ro + halfSize);
        var t2 = m * (-ro - halfSize);

        var tN = MathF.Max(t1.X, t1.Y);
        var tF = MathF.Min(t2.X, t2.Y);

        if (tN > tF || tF < 0) return null;

        return tN < 0 ? new[] { tF } : new[] { tN, tF };
    }
    public static float[]? Intersection(FRay3 ray, FBox3 aabb)
    {
        var ro = ray.Origin - aabb.Center;

        var m = FVector3.One / ray.Direction;
        var s = new FVector3(
            ray.Direction.X < 0.0 ? 1 : -1,
            ray.Direction.Y < 0.0 ? 1 : -1,
            ray.Direction.Z < 0.0 ? 1 : -1
        );
        
        var halfSize = s * aabb.HalfSize;
        var t1 = m * (-ro + halfSize);
        var t2 = m * (-ro - halfSize);

        var tN = MathF.Max(t1.X, MathF.Max(t1.Y, t1.Z));
        var tF = MathF.Min(t2.X, MathF.Min(t2.Y, t2.Z));

        if (tN > tF || tF < 0) return null;

        return tN < 0 ? [tF] : [tN, tF];
    }

    public static FVector2? BoxCollision(FVector2 aSize, FMatrix3x3 aTransform, FVector2 bSize, FMatrix3x3 bTransform)
    {
        var half = aSize * 0.5f;
        var p1 = new FVector2(aTransform * new FVector3(-half.X, -half.Y, 1));
        var p2 = new FVector2(aTransform * new FVector3(-half.X, half.Y, 1));
        var p3 = new FVector2(aTransform * new FVector3(half.X, half.Y, 1));
        var p4 = new FVector2(aTransform * new FVector3(half.X, -half.Y, 1));

        var inverted = bTransform.Inverse;
        var t = Intersection(new FLine2(p1, p2), bSize, inverted);
        if (t != null)
            return FVector2.Lerp(p1, p2, t.Sum() / t.Length);
        
        t = Intersection(new FLine2(p2, p3), bSize, inverted);
        if (t != null)
            return FVector2.Lerp(p2, p3, t.Sum() / t.Length);
        
        t = Intersection(new FLine2(p3, p4), bSize, inverted);
        if (t != null)
            return FVector2.Lerp(p3, p4, t.Sum() / t.Length);

        t = Intersection(new FLine2(p4, p1), bSize, inverted);
        if (t != null)
            return FVector2.Lerp(p4, p1, t.Sum() / t.Length);
        
        return null;
    }
    public static FVector3? BoxCollision(FVector3 aSize, FMatrix4x4 aTransform, FVector3 bSize, FMatrix4x4 bTransform)
    {
        throw new NotImplementedException();
    }
    
    public static float ReflectionCoefficientSPolarized(FVector3 dir, FVector3 refraction, FVector3 normal, float n1, float n2) {
        var dot = FVector3.Dot(normal, normal);
        var cosDir = FVector3.Dot(dir, normal) / dot;
        var cosRef = FVector3.Dot(refraction, normal) / dot;
        
        return (n1 * cosDir - n2 * cosRef) / (n1 * cosDir + n2 * cosRef);
    }
    public static float ReflectionCoefficientPPolarized(FVector3 dir, FVector3 refraction, FVector3 normal, float n1, float n2) {
        var dot = FVector3.Dot(normal, normal);
        var cosDir = FVector3.Dot(dir, normal) / dot;
        var cosRef = FVector3.Dot(refraction, normal) / dot;

        return (n2 * cosDir - n1 * cosRef) / (n2 * cosDir + n1 * cosRef);
    }
    public static float ReflectionCoefficientCombined(FVector3 dir, FVector3 refraction, FVector3 normal, float n1, float n2) {
        var dot = FVector3.Dot(normal, normal);
        var cosDir = FVector3.Dot(dir, normal) / dot;
        var cosRef = FVector3.Dot(refraction, normal) / dot;

        var rs = (n1 * cosDir - n2 * cosRef) / (n1 * cosDir + n2 * cosRef);
        var rp = (n2 * cosDir - n1 * cosRef) / (n2 * cosDir + n1 * cosRef);

        return MathF.Sqrt(rs * rs + rp * rp);
    }
}