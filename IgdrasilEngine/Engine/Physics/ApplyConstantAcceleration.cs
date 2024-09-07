using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Physics;

public class ApplyConstantAcceleration : ECS.System
{
    [SerializableField] [EditInInspector] public Vector2 Acceleration = new(0, 0);
    public override void Update(Entity entity, float deltaTime)
    {
        var rigidbody = entity.GetFirstComponent<RigidbodyData>();
        if (rigidbody == null || rigidbody.IsStatic) return;
        rigidbody.Acceleration += Acceleration;
    }
}