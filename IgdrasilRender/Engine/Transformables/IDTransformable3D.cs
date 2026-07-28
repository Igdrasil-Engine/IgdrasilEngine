
using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Matrices;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Transformables;





/// <summary>
/// Интерфейс для 3D трансформируемых объектов
/// </summary>
public interface IDTransformable3D
{
    /// <summary>
    /// Масштаб объекта
    /// </summary>
    [SerializableField, ShowInInspector] public DVector3 Scale { get; set; }
    /// <summary>
    /// Позиция объекта
    /// </summary>
    [SerializableField, ShowInInspector] public DVector3 Position { get; set; }
    /// <summary>
    /// Поворот объекта в кватернионе
    /// </summary>
    [SerializableField, ShowInInspector] public DQuaternion Rotation { get; set; }

    /// <summary>
    /// Применяет трансформации объекта к матрице
    /// </summary>
    /// <param name="transformable3D">Объект, трансформации которого применяются</param>
    /// <param name="mtx">Матрица, к которой применяются трансформации</param>
    public static void Apply(IDTransformable3D transformable, ref DMatrix4x4 mtx)
    {
        DMatrix4x4.Scale(ref mtx, transformable.Scale);
        DMatrix4x4.Translate(ref mtx, transformable.Position);
        DMatrix4x4.Rotate(ref mtx, transformable.Rotation);
    }
}