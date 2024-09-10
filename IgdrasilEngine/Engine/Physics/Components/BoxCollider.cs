using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Physics.Components;

public class BoxCollider : Component
{
    public Box2 ScalingFactor { get; set; } = new(Vector2.One, Vector2.One);
}