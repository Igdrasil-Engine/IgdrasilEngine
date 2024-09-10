using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Lines;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.BVH.Rect;

namespace IgdrasilEngine.Engine.Physics;

public static class Physics
{
    private static readonly RectBVH2D<Collider> Colliders = new();
    private static readonly List<Collider> Buffer = new();
    
    internal static void Load(Collection collection)
    {
        foreach (var collider in collection.Entities.Select(Collider.Create)
                     .OfType<IEnumerable<Collider>>()
                     .SelectMany(colliders => colliders))
            Colliders.Add(collider);
        
        foreach (var value in collection.Collections.Values)
            Load(value);
    }
    internal static void Unload()
    {
        Colliders.Clear();
    }
    
    public static void Intersection(Line line, Box2 box)
    {
        
    }
    public static void Intersection(Ray ray, Box2 box)
    {
        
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
        colliders.AddRange(Buffer.Select(collider => (collider.Entity, collider.BoxCollider)));
    }
    
    private class Collider : RectBVH2DTransform<Collider>
    {

        protected internal override Box2 TreeAABB { get; set; }
        public Entity Entity { get; }
        public BoxCollider BoxCollider { get; }
        

        private Collider(Entity entity, BoxCollider boxCollider)
        {
            Entity = entity;
            BoxCollider = boxCollider;
        }
        
        
        public static IEnumerable<Collider>? Create(Entity entity)
        {
            var boxColliders = entity.GetComponents<BoxCollider>();
            return boxColliders?.Select(collider => new Collider(entity, (BoxCollider) collider));
        }
    }
}