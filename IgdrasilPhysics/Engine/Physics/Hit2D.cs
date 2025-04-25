using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;

namespace IgdrasilEngine.Engine.Physics;

public struct Hit2D
{
    public Vector2 Position { get; }
    public Vector2 Normal { get; }
    public AbstractBoxCollider2D Collider { get; }
    public Entity? Source { get; }
    
    public Hit2D(Entity? source, AbstractBoxCollider2D collider, Vector2 position, Vector2 normal)
    {
        Position = position;
        Collider = collider;
        Normal = normal;
        Source = source;
    }
}