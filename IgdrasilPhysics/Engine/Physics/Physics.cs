using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Lines;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;
using IgdrasilEngine.Engine.Utils.BVH.Rect;

namespace IgdrasilEngine.Engine.Physics;

public static class Physics
{
    private static readonly RectBVH2D<AbstractBoxCollider> Colliders = new();
    private static readonly List<AbstractBoxCollider> Buffer = [];
    
    internal static void Load(List<Entity> entities)
    {
        foreach (var collider in entities.SelectMany(entity => 
                     entity.GetComponents<AbstractBoxCollider>()))
                Colliders.OptimizedAdd(collider);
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

    public static void Raycast(Ray ray, List<Hit> hits)
    {
        Colliders.Raycast(ray, Buffer);
        foreach (var collider in Buffer)
        {
            var t = collider.Transform.Inverted();
            var point = MathUtils.Intersection(ray, Vector2.One, t);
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
            var point = MathUtils.Intersection(line, Vector2.One, t);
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