using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Game.Components;

namespace IgdrasilEngine.Engine.Physics;

public class Rigidbody : ECS.System
{
    public override void Start(Entity entity)
    {
        
    }

    public override void Update(Entity entity, float deltaTime)
    {
        var transform = entity.GetFirstComponent<Transform>();
        if (transform == null) return;
        var rigidbody = entity.GetFirstComponent<RigidbodyData>();
        if (rigidbody == null || rigidbody.IsStatic) return;
        
        rigidbody.Velocity += rigidbody.Acceleration * deltaTime;
        transform.Position += rigidbody.Velocity * deltaTime;
        rigidbody.Acceleration = Vector2.Zero;
    }

    public override void End(Entity entity)
    {
        
    }
}