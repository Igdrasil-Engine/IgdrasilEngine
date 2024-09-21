using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Physics.Components;

public class RigidbodyData : Component
{
    public override Entity? Entity { get; internal set; }
    [SerializableField] public bool IsStatic { get; set; } = false;
    [SerializableField] public float Mass { get; set; } = 1.0f;
    [SerializableField] public Vector2 Velocity { get; set; } = Vector2.Zero;
    [SerializableField] public Vector2 Acceleration { get; set; } = Vector2.Zero;

    public void AddForce(Vector2 force)
    {
        Acceleration += force / Mass;
    }
    public void AddImpulse(Vector2 impulse)
    {
        Velocity += impulse / Mass;
    }

}