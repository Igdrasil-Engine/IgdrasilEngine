using IgdrasilEngine.Engine.Utils.Math;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.SceneManagement;

public interface ITransformable
{
    public Vector2 Scale { get; set; }
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Vector2 Center { get; set; }

    public void Apply(ref Matrix3 mtx)
    {
        TransformMath.Translate(ref mtx, Position);
        TransformMath.Rotate(ref mtx, Rotation, Center);
        TransformMath.Scale(ref mtx, Scale, Center);
    }
}