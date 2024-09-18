using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;

namespace IgdrasilEngine.Engine.Physics;

public class Hit
{
    public Vector2 Position { get; }
    public Vector2 Normal { get; }
    public BoxCollider Collider { get; }
    public Entity? Source { get; }

    public Hit(Entity? source, BoxCollider collider, Vector2 position, Vector2 normal)
    {
        Position = position;
        Collider = collider;
        Normal = normal;
        Source = source;
    }
}