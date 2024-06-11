using IgdrasilEngine.Engine.Utils.Math;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.SceneManagement;

public interface ITransformable
{
    public Vector2 Scale { get; set; }
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Vector2 Center { get; set; }

    public static void Apply(ITransformable transformable, ref Matrix3 mtx)
    {
        TransformMath.Translate(ref mtx, transformable.Position);
        TransformMath.Rotate(ref mtx, transformable.Rotation, transformable.Center);
        TransformMath.Scale(ref mtx, transformable.Scale, transformable.Center);
    }
}