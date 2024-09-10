using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;

namespace IgdrasilEngine.Engine.Physics.Systems;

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

        var delta = rigidbody.Acceleration * deltaTime;
        
        // TODO: Test Collision
        
        rigidbody.Velocity += delta;
        transform.Position += rigidbody.Velocity * deltaTime;
        rigidbody.Acceleration = Vector2.Zero;
    }
    
    

    public override void End(Entity entity)
    {
        
    }
}