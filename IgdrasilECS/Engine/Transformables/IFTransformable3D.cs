
using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Matrices;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Transformables;





/// <summary>
/// Интерфейс для 3D трансформируемых объектов
/// </summary>
public interface IFTransformable3D
{
    /// <summary>
    /// Масштаб объекта
    /// </summary>
    [SerializableField, ShowInInspector] public FVector3 Scale { get; set; }
    /// <summary>
    /// Позиция объекта
    /// </summary>
    [SerializableField, ShowInInspector] public FVector3 Position { get; set; }
    /// <summary>
    /// Поворот объекта в кватернионе
    /// </summary>
    [SerializableField, ShowInInspector] public FQuaternion Rotation { get; set; }

    /// <summary>
    /// Применяет трансформации объекта к матрице
    /// </summary>
    /// <param name="transformable3D">Объект, трансформации которого применяются</param>
    /// <param name="mtx">Матрица, к которой применяются трансформации</param>
    public static void Apply(IFTransformable3D transformable, ref FMatrix4x4 mtx)
    {
        FMatrix4x4.Scale(ref mtx, transformable.Scale);
        FMatrix4x4.Translate(ref mtx, transformable.Position);
        FMatrix4x4.Rotate(ref mtx, transformable.Rotation);
    }
}