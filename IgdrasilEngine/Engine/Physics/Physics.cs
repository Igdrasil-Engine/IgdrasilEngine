using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Lines;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.Physics;

public static class Physics
{
    private static readonly RectBVH2D<BoxCollider> Colliders = new();
    private static readonly List<BoxCollider> Buffer = new();
    
    internal static void Load(Collection collection)
    {
        foreach (var collider in collection.Entities.Select(entity => entity.GetFirstComponent<BoxCollider>()))
            if (collider is not null)
                Colliders.OptimizedAdd(collider);
        
        foreach (var value in collection.Collections.Values)
            Load(value);
    }
    internal static void Unload()
    {
        Colliders.Clear();
    }

    public static RectBVH2D<BoxCollider> GetColliders()
    {
        return Colliders;
    }
    
    public static Vector2? Intersection(Line line, Vector2 size, Matrix3x3 transform)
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
        
        return line.Start + delta * (tN > 0 ? tN : tF);
    }
    public static Vector2? Intersection(Line line, Box2 aabb)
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
        
        return line.Start + delta * (tN > 0 ? tN : tF);
    }
    
    public static Vector2? Intersection(Ray ray, Vector2 size, Matrix3x3 transform)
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

        return ray.Origin + ray.Direction * (tN > 0 ? tN : tF);
    }
    public static Vector2? Intersection(Ray ray, Box2 aabb)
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

        return ray.Origin + ray.Direction * (tN > 0 ? tN : tF);
    }

    public static void Raycast(Ray ray)
    {
        
    }
    public static void Linecast(Line line)
    {
        
    }

    public static void NearestColliders(Vector2 position, float radius, List<(Entity, BoxCollider)> colliders)
    {
        Buffer.Clear();
        Colliders.FindNearest(position, radius, Buffer);
        colliders.AddRange(Buffer.Select(collider => (collider.Entity, collider)));
    }
}