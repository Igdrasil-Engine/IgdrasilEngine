using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;

namespace IgdrasilEngine.Engine.Physics;

public class Hit
{
    public Vector2 Position { get; }
    public BoxCollider Collider { get; }

    public Hit(Vector2 position, BoxCollider collider)
    {
        Position = position;
        Collider = collider;
    }
}