using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Lines;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Tilemap.Collision;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEngine.Engine.Physics;

public static class Physics
{
    private static readonly RectBVH2D<AbstractBoxCollider> Colliders = new();
    private static readonly List<AbstractBoxCollider> Buffer = new();
    
    internal static void Load(Collection collection)
    {
        foreach (var collider in collection.Entities.SelectMany(entity => 
                     entity.GetComponents<AbstractBoxCollider>() ?? Array.Empty<Component>()))
            if (collider is AbstractBoxCollider boxCollider)
                Colliders.OptimizedAdd(boxCollider);
        
        foreach (var value in collection.Collections.Values)
            Load(value);
    }
    public static void AddCollider(AbstractBoxCollider collider) => Colliders.OptimizedAdd(collider);
    public static void RemoveCollider(AbstractBoxCollider collider) => Colliders.Remove(collider);
    
    internal static void Unload()
    {
        Colliders.Clear();
    }

    public static RectBVH2D<AbstractBoxCollider> GetColliders()
    {
        return Colliders;
    }
    
    public static float[]? Intersection(Line line, Vector2 size, Matrix3x3 transform)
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
        
        return tN < 0 ? new[] { tF } : tF > 1 ? new []{ tN } : new[] { tN, tF };
    }
    public static float[]? Intersection(Line line, Box2 aabb)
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
    
    public static float[]? Intersection(Ray ray, Vector2 size, Matrix3x3 transform)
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
    public static float[]? Intersection(Ray ray, Box2 aabb)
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

    public static Vector2? BoxCollision(Vector2 aSize, Matrix3x3 aTransform, Vector2 bSize, Matrix3x3 bTransform)
    {
        var half = aSize * 0.5f;
        var p1 = new Vector2(aTransform * new Vector3(-half.X, -half.Y, 1));
        var p2 = new Vector2(aTransform * new Vector3(-half.X, half.Y, 1));
        var p3 = new Vector2(aTransform * new Vector3(half.X, half.Y, 1));
        var p4 = new Vector2(aTransform * new Vector3(half.X, -half.Y, 1));

        var inverted = bTransform.Inverted();
        var t = Intersection(new Line(p1, p2), bSize, inverted);
        if (t != null)
            return Vector2.Lerp(p1, p2, t.Sum() / t.Length);
        
        t = Intersection(new Line(p2, p3), bSize, inverted);
        if (t != null)
            return Vector2.Lerp(p2, p3, t.Sum() / t.Length);
        
        t = Intersection(new Line(p3, p4), bSize, inverted);
        if (t != null)
            return Vector2.Lerp(p3, p4, t.Sum() / t.Length);

        t = Intersection(new Line(p4, p1), bSize, inverted);
        if (t != null)
            return Vector2.Lerp(p4, p1, t.Sum() / t.Length);
        
        return null;
    }

    public static void Raycast(Ray ray, List<Hit> hits)
    {
        Colliders.Raycast(ray, Buffer);
        foreach (var collider in Buffer)
        {
            var t = collider.Transform.Inverted();
            var point = Intersection(ray, Vector2.One, t);
            if (point == null) continue;
            var p = ray.Origin + ray.Direction * point[0];
            
            var dir = new Vector2(t * new Vector3(p));
            var normal = MathF.Abs(dir.X) > MathF.Abs(dir.Y)
                ? new Vector2(MathF.Sign(dir.X), 0)
                : new Vector2(0, MathF.Sign(dir.Y));
            hits.Add(new Hit(null, collider, p, 
                new Vector2(collider.Transform * new Vector3(normal, 0))));
        }

        Buffer.Clear();
    }
    public static void Linecast(Line line, List<Hit> hits)
    {
        Colliders.Linecast(line, Buffer);
        foreach (var collider in Buffer)
        {
            var t = collider.Transform.Inverted();
            var point = Intersection(line, Vector2.One, t);
            if (point == null) continue;
            var p = Vector2.Lerp(line.Start, line.End, point[0]);
            var dir = new Vector2(t * new Vector3(p));

            var normal = MathF.Abs(dir.X) > MathF.Abs(dir.Y)
                ? new Vector2(MathF.Sign(dir.X), 0)
                : new Vector2(0, MathF.Sign(dir.Y));
            
            hits.Add(new Hit(null, collider, p,
                new Vector2(collider.Transform * new Vector3(normal, 0))));
        }

        Buffer.Clear();
    }

    public static void NearestColliders(Vector2 position, float radius, List<AbstractBoxCollider> colliders)
    {
        Colliders.FindNearest(position, radius, colliders);
    }
}