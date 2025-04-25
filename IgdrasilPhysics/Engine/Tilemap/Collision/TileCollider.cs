using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Tilemap.Collision;

public class TileCollider : ITransformable2D
{
    public Vector2 Scale { get; set; } = Vector2.One;
    public Vector2 Position { get; set; } = Vector2.Zero;
    public float Rotation { get; set; } = 0;
    public Vector2 Center { get; set; } = Vector2.Zero;


}