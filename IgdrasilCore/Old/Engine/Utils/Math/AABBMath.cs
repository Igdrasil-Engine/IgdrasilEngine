using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Utils.Math;

public class AABBMath
{
    public static Box2 Union(Box2 AABB1, Box2 AABB2)
    {
        return new Box2(
            Vector2.ComponentMin(AABB1.Min, AABB2.Min),
            Vector2.ComponentMax(AABB1.Max, AABB2.Max)
        );
    }
    public static Box3 Union(Box3 AABB1, Box3 AABB2)
    {
        return new Box3(
            Vector3.ComponentMin(AABB1.Min, AABB2.Min),
            Vector3.ComponentMax(AABB1.Max, AABB2.Max)
        );
    }
    
    public static Box2 Intersection(Box2 AABB1, Box2 AABB2)
    {
        return new Box2(
            Vector2.ComponentMax(AABB1.Min, AABB2.Min),
            Vector2.ComponentMin(AABB1.Max, AABB2.Max)
        );
    }
    public static Box3 Intersection(Box3 AABB1, Box3 AABB2)
    {
        return new Box3(
            Vector3.ComponentMax(AABB1.Min, AABB2.Min),
            Vector3.ComponentMin(AABB1.Max, AABB2.Max)
        );
    }
    
    public static bool SphereIntersection(Box2 AABB, Vector2 origin, float radius)
    {
        var closest = new Vector2(
            MathF.Max(AABB.Min.X, MathF.Min(origin.X, AABB.Max.X)),
            MathF.Max(AABB.Min.Y, MathF.Min(origin.Y, AABB.Max.Y))
        );
        return Vector2.DistanceSquared(origin, closest) < radius * radius;
    }
    public static bool SphereIntersection(Box3 AABB, Vector3 origin, float radius)
    {
        var closest = new Vector3(
            MathF.Max(AABB.Min.X, MathF.Min(origin.X, AABB.Max.X)),
            MathF.Max(AABB.Min.Y, MathF.Min(origin.Y, AABB.Max.Y)),
            MathF.Max(AABB.Min.Z, MathF.Min(origin.Z, AABB.Max.Z))
        );
        return Vector3.DistanceSquared(origin, closest) < radius * radius;
    } 

    public static float Distance(Box2 AABB, Vector2 point)
    {
        var dx = MathF.Max(MathF.Abs(point.X - AABB.Center.X) - AABB.HalfSize.X, 0);
        var dy =  MathF.Max(MathF.Abs(point.Y - AABB.Center.Y) - AABB.HalfSize.Y, 0);
        return MathF.Sqrt(dx * dx + dy * dy);
    }
    public static float Distance(Box3 AABB, Vector3 point)
    {
        var dx = MathF.Max(MathF.Abs(point.X - AABB.Center.X) - AABB.HalfSize.X, 0);
        var dy =  MathF.Max(MathF.Abs(point.Y - AABB.Center.Y) - AABB.HalfSize.Y, 0);
        var dz =  MathF.Max(MathF.Abs(point.Z - AABB.Center.Z) - AABB.HalfSize.Z, 0);
        return MathF.Sqrt(dx * dx + dy * dy + dz * dz);
    }
    
    public static float Distance(Box2 AABB1, Box2 AABB2)
    {
        var u = Vector2.ComponentMax(Vector2.Zero, AABB1.Min - AABB2.Max);
        var v = Vector2.ComponentMax(Vector2.Zero, AABB2.Min - AABB1.Max);
        return MathF.Sqrt(u.LengthSquared + v.LengthSquared);
    }
    public static float Distance(Box3 AABB1, Box3 AABB2)
    {
        var u = Vector3.ComponentMax(Vector3.Zero, AABB1.Min - AABB2.Max);
        var v = Vector3.ComponentMax(Vector3.Zero, AABB2.Min - AABB1.Max);
        return MathF.Sqrt(u.LengthSquared + v.LengthSquared);
    }
}