using IgdrasilEngine.Engine.Math.Box;

namespace IgdrasilEngine.Engine.Tilemap.Collision;

public class TileWithColliders : Tile
{
    public IReadOnlyList<TileCollider> Colliders { get; }
    public TileWithColliders(string textureName, Box2 uv, TileCollider[] colliders) : base(textureName, uv)
    {
        Colliders = colliders;
    }

    public TileWithColliders(string textureName, TileCollider[] colliders) : base(textureName)
    {
        Colliders = colliders;
    }
}