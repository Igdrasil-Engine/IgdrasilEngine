using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;

namespace IgdrasilEngine.Engine.Physics.Systems;

public class Rigidbody : ECS.System
{
    public override void Start(Entity entity)
    {
        var collider = entity.GetFirstComponent<AbstractBoxCollider>();
        if (collider == null) return;
        collider.OnCollision += OnCollision;
    }

    public override void Update(Entity entity, float deltaTime)
    {
        var transform = entity.GetFirstComponent<Transform>();
        if (transform == null) return;
        var rigidbody = entity.GetFirstComponent<RigidbodyData>();
        if (rigidbody == null || rigidbody.IsStatic) return;
        var colliders = entity.GetComponents<AbstractBoxCollider>();
        if (colliders == null) return;

        foreach (var collider in colliders.OfType<AbstractBoxCollider>())
            collider.TestCollision();
        
        rigidbody.Velocity += rigidbody.Acceleration * deltaTime;
        transform.Position += rigidbody.Velocity * deltaTime;
        rigidbody.Acceleration = Vector2.Zero;
    }

    private static void OnCollision(Hit hit)
    {
        if (hit.Source == null) return;
        var transform = hit.Source.GetFirstComponent<Transform>();
        if (transform == null) return;
        var rigidbody = hit.Source.GetFirstComponent<RigidbodyData>();
        if (rigidbody == null || rigidbody.IsStatic) return;
        rigidbody.Acceleration = Math.Math.Reflect(rigidbody.Acceleration, hit.Normal);
        rigidbody.Velocity = Math.Math.Reflect(rigidbody.Velocity, hit.Normal);
    }

    public override void End(Entity entity)
    {
        var collider = entity.GetFirstComponent<AbstractBoxCollider>();
        if (collider == null) return;
        collider.OnCollision -= OnCollision;
    }
}