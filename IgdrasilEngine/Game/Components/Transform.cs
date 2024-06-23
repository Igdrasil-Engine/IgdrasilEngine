using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.SceneManagement;

namespace IgdrasilEngine.Game.Components;

public class Transform : BVH2DTransform<Transform>, ITransformable
{
    public Vector2 Scale { get; set; }
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Vector2 Center { get; set; }

    protected internal override Vector2 TreePosition
    {
        get => Position;
        set => Position = value;
    }
}