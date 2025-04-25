using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;

namespace IgdrasilEngine.Engine.Physics.Systems;

public class Rigidbody2D : ECS.System
{
    public override void OnStart(Entity entity)
    {
        var collider = entity.GetComponent<AbstractBoxCollider2D>();
        if (collider == null) return;
        collider.OnCollision += OnCollision;
    }

    public override void OnUpdate(Entity entity, float deltaTime)
    {
        var transform = entity.GetComponent<Transform>();
        if (transform == null) return;
        var rigidbody = entity.GetComponent<RigidbodyData2D>();
        if (rigidbody == null || rigidbody.IsStatic) return;
        var colliders = entity.GetComponents<AbstractBoxCollider2D>();
        if (colliders == null) return;
        foreach (var collider in colliders)
            collider.TestCollision();
        
        rigidbody.Velocity += rigidbody.Acceleration * deltaTime;
        transform.Position += new Vector3(rigidbody.Velocity * deltaTime, 0);
        rigidbody.Acceleration = Vector2.Zero;
    }

    private static void OnCollision(Hit2D hit)
    {
        if (hit.Source == null) return;
        var transform = hit.Source.GetComponent<Transform>();
        if (transform == null) return;
        var rigidbody = hit.Source.GetComponent<RigidbodyData2D>();
        if (rigidbody == null || rigidbody.IsStatic) return;
        rigidbody.Acceleration = Math.MathUtils.Reflect(rigidbody.Acceleration, hit.Normal);
        rigidbody.Velocity = Math.MathUtils.Reflect(rigidbody.Velocity, hit.Normal);
    }

    public override void OnEnd(Entity entity)
    {
        var collider = entity.GetComponent<AbstractBoxCollider2D>();
        if (collider == null) return;
        collider.OnCollision -= OnCollision;
    }
}