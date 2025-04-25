using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;

namespace IgdrasilEngine.Engine.Physics.Systems;

public class ApplyConstantAcceleration : ECS.System
{
    [SerializableField] [ShowInInspector] public Vector2 Acceleration = new(0, 0);
    public override void OnUpdate(Entity entity, float deltaTime)
    {
        var rigidbody = entity.GetComponent<RigidbodyData2D>();
        if (rigidbody == null || rigidbody.IsStatic) return;
        rigidbody.Acceleration += Acceleration;
    }
}