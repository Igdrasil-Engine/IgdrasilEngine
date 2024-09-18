using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Physics.Components;

public class RigidbodyData : Component
{
    public override Entity? Entity { get; internal set; }
    public bool IsStatic { get; set; } = false;
    public float Mass { get; set; } = 1.0f;
    public Vector2 Velocity { get; set; } = Vector2.Zero;
    public Vector2 Acceleration { get; set; } = Vector2.Zero;

    public void AddForce(Vector2 force)
    {
        Acceleration += force / Mass;
    }
    public void AddImpulse(Vector2 impulse)
    {
        Velocity += impulse / Mass;
    }

}