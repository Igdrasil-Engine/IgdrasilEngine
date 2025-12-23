using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine;

public interface ITransformable3D
{
    [SerializableField, ShowInInspector] public FVector3 Scale { get; set; }
    [SerializableField, ShowInInspector] public FVector3 Position { get; set; }
    [SerializableField, ShowInInspector] public FQuaternion Rotation { get; set; }

    public static void Apply(ITransformable3D transformable3D, ref FMatrix4x4 mtx)
    {
        FMatrix4x4.Scale(ref mtx, transformable3D.Scale);
        FMatrix4x4.Translate(ref mtx, transformable3D.Position);
        FMatrix4x4.Rotate(ref mtx, transformable3D.Rotation);
    }
}