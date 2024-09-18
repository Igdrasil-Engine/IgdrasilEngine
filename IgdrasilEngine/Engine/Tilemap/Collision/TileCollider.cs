using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.SceneManagement;

namespace IgdrasilEngine.Engine.Tilemap.Collision;

public class TileCollider : ITransformable
{
    public Vector2 Scale { get; set; } = Vector2.One;
    public Vector2 Position { get; set; } = Vector2.Zero;
    public float Rotation { get; set; } = 0;
    public Vector2 Center { get; set; } = Vector2.Zero;


}