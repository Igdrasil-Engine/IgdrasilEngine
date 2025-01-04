using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.SceneManagement;

public interface ITransformable
{
    [SerializableField, ShowInInspector] public Vector2 Scale { get; set; }
    [SerializableField, ShowInInspector] public Vector2 Position { get; set; }
    [SerializableField, ShowInInspector] public float Rotation { get; set; }
    [SerializableField, ShowInInspector] public Vector2 Center { get; set; }

    public static void Apply(ITransformable transformable, ref Matrix3x3 mtx)
    {
        Matrix3x3.Translate(ref mtx, transformable.Position);
        Matrix3x3.Rotate(ref mtx, transformable.Rotation, transformable.Center);
        Matrix3x3.Scale(ref mtx, transformable.Scale, transformable.Center);
    }
}