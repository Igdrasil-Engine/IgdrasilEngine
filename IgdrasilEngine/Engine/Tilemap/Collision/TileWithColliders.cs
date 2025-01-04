using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Box;

namespace IgdrasilEngine.Engine.Tilemap.Collision;

public class TileWithColliders : Tile
{
    [SerializableField] private TileCollider[] _colliders;
    public IReadOnlyList<TileCollider> Colliders => _colliders;
    public TileWithColliders(string textureName, Box2 uv, TileCollider[] colliders) : base(textureName, uv)
    {
        _colliders = colliders;
    }

    public TileWithColliders(string textureName, TileCollider[] colliders) : base(textureName)
    {
        _colliders = colliders;
    }
}