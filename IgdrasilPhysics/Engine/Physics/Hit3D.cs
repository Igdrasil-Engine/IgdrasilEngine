using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;

namespace IgdrasilEngine.Engine.Physics;

public struct Hit3D
{
    public Vector3 Position { get; }
    public Vector3 Normal { get; }
    public AbstractBoxCollider3D Collider { get; }
    public Entity? Source { get; }
    
    public Hit3D(Entity? source, AbstractBoxCollider3D collider, Vector3 position, Vector3 normal)
    {
        Position = position;
        Collider = collider;
        Normal = normal;
        Source = source;
    }
}