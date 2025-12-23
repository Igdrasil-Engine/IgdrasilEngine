using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine;

public interface ITransformable2D
{
    [SerializableField, ShowInInspector] public FVector2 Scale { get; set; }
    [SerializableField, ShowInInspector] public FVector2 Position { get; set; }
    [SerializableField, ShowInInspector] public float Rotation { get; set; }

    public static void Apply(ITransformable2D transformable, ref FMatrix3x3 mtx)
    {
        FMatrix3x3.Scale(ref mtx, transformable.Scale);
        FMatrix3x3.Translate(ref mtx, transformable.Position);
        FMatrix3x3.Rotate(ref mtx, transformable.Rotation);
    }
}