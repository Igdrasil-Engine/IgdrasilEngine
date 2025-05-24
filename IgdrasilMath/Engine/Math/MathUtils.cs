using IgdrasilEngine.Engine.Math.Box;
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
    public static float InverseLerp(float a, float b, float x)
    {
        var dst = b - a;
        if (dst == 0) return 0;
        return (x - a) / dst;
    }
    public static float Clamp(this float value, float min, float max)
    {
        return MathF.Min(max, MathF.Max(min, value));
    }

    public static Vector2 Reflect(this Vector2 vector, Vector2 normal)
    {
        var normalLength = 2 * Vector2.Dot(normal, vector) / normal.LengthSquared;
        return vector - normal * normalLength;
    }
    public static Vector3 Reflect(this Vector3 vector, Vector3 normal)
    {
        var normalLength = 2 * Vector3.Dot(normal, vector) / normal.LengthSquared;
        return vector - normal * normalLength;
    }
    public static float[]? Intersection(Line2 line, Vector2 size, Matrix3x3 transform)
    {
        var delta = line.End - line.Start;
        var rd = new Vector2(transform * new Vector3(delta, 0));
        var ro = new Vector2(transform * new Vector3(line.Start));

        var m = Vector2.One / rd;
        var s = new Vector2(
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
    public static float[]? Intersection(Line2 line, Box2 aabb)
    {
        var delta = line.End - line.Start;
        var ro = line.Start - aabb.Center;

        var m = Vector2.One / delta;
        var s = new Vector2(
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
    public static float[]? Intersection(Line3 line, Box3 aabb)
    {
        var delta = line.End - line.Start;
        var ro = line.Start - aabb.Center;

        var m = Vector3.One / delta;
        var s = new Vector3(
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
    public static float[]? Intersection(Line3 line, Box3 aabb, Matrix4x4 transform)
    {
        var delta = line.End - line.Start;
        var rd = new Vector3(transform * new Vector4(delta, 0));
        var ro = new Vector3(transform * new Vector4(line.Start));

        var m = Vector3.One / delta;
        var s = new Vector3(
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
    
    public static float[]? Intersection(Ray2 ray, Vector2 size, Matrix3x3 transform)
    {
        var rd = new Vector2(transform * new Vector3(ray.Direction, 0));
        var ro = new Vector2(transform * new Vector3(ray.Origin));

        var m = Vector2.One / rd;
        var s = new Vector2(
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
    public static float[]? Intersection(Ray2 ray, Box2 aabb)
    {
        var ro = ray.Origin - aabb.Center;

        var m = Vector2.One / ray.Direction;
        var s = new Vector2(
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
    public static float[]? Intersection(Ray3 ray, Box3 aabb)
    {
        var ro = ray.Origin - aabb.Center;

        var m = Vector3.One / ray.Direction;
        var s = new Vector3(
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

    public static Vector2? BoxCollision(Vector2 aSize, Matrix3x3 aTransform, Vector2 bSize, Matrix3x3 bTransform)
    {
        var half = aSize * 0.5f;
        var p1 = new Vector2(aTransform * new Vector3(-half.X, -half.Y, 1));
        var p2 = new Vector2(aTransform * new Vector3(-half.X, half.Y, 1));
        var p3 = new Vector2(aTransform * new Vector3(half.X, half.Y, 1));
        var p4 = new Vector2(aTransform * new Vector3(half.X, -half.Y, 1));

        var inverted = bTransform.Inverted();
        var t = Intersection(new Line2(p1, p2), bSize, inverted);
        if (t != null)
            return Vector2.Lerp(p1, p2, t.Sum() / t.Length);
        
        t = Intersection(new Line2(p2, p3), bSize, inverted);
        if (t != null)
            return Vector2.Lerp(p2, p3, t.Sum() / t.Length);
        
        t = Intersection(new Line2(p3, p4), bSize, inverted);
        if (t != null)
            return Vector2.Lerp(p3, p4, t.Sum() / t.Length);

        t = Intersection(new Line2(p4, p1), bSize, inverted);
        if (t != null)
            return Vector2.Lerp(p4, p1, t.Sum() / t.Length);
        
        return null;
    }
    public static Vector3? BoxCollision(Vector3 aSize, Matrix4x4 aTransform, Vector3 bSize, Matrix4x4 bTransform)
    {
        throw new NotImplementedException();
    }
    
    public static float ReflectionCoefficientSPolarized(Vector3 dir, Vector3 refraction, Vector3 normal, float n1, float n2) {
        var dot = Vector3.Dot(normal, normal);
        var cosDir = Vector3.Dot(dir, normal) / dot;
        var cosRef = Vector3.Dot(refraction, normal) / dot;
        
        return (n1 * cosDir - n2 * cosRef) / (n1 * cosDir + n2 * cosRef);
    }
    public static float ReflectionCoefficientPPolarized(Vector3 dir, Vector3 refraction, Vector3 normal, float n1, float n2) {
        var dot = Vector3.Dot(normal, normal);
        var cosDir = Vector3.Dot(dir, normal) / dot;
        var cosRef = Vector3.Dot(refraction, normal) / dot;

        return (n2 * cosDir - n1 * cosRef) / (n2 * cosDir + n1 * cosRef);
    }
    public static float ReflectionCoefficientCombined(Vector3 dir, Vector3 refraction, Vector3 normal, float n1, float n2) {
        var dot = Vector3.Dot(normal, normal);
        var cosDir = Vector3.Dot(dir, normal) / dot;
        var cosRef = Vector3.Dot(refraction, normal) / dot;

        var rs = (n1 * cosDir - n2 * cosRef) / (n1 * cosDir + n2 * cosRef);
        var rp = (n2 * cosDir - n1 * cosRef) / (n2 * cosDir + n1 * cosRef);

        return MathF.Sqrt(rs * rs + rp * rp);
    }
}