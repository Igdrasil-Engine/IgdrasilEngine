using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine;

public interface ITransformable3D
{
    [SerializableField, ShowInInspector] public Vector3 Scale { get; set; }
    [SerializableField, ShowInInspector] public Vector3 Position { get; set; }
    [SerializableField, ShowInInspector] public Quaternion Rotation { get; set; }
    [SerializableField, ShowInInspector] public Vector3 Center { get; set; }

    public static void Apply(ITransformable3D transformable3D, ref Matrix4x4 mtx)
    {
        Matrix4x4.Scale(ref mtx, transformable3D.Scale, transformable3D.Center);
        Matrix4x4.Translate(ref mtx, transformable3D.Position);
        Matrix4x4.Rotate(ref mtx, transformable3D.Rotation, transformable3D.Center);
    }
}