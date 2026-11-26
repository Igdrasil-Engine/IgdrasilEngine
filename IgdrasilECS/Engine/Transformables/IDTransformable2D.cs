
using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Matrices;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Transformables;





/// <summary>
/// Интерфейс для 2D трансформируемых объектов
/// </summary>
public interface IDTransformable2D
{
    /// <summary>
    /// Масштаб объекта
    /// </summary>
    [SerializableField, ShowInInspector] public DVector2 Scale { get; set; }
    /// <summary>
    /// Позиция объекта
    /// </summary>
    [SerializableField, ShowInInspector] public DVector2 Position { get; set; }
    /// <summary>
    /// Поворот объекта в кватернионе
    /// </summary>
    [SerializableField, ShowInInspector] public double Rotation { get; set; }

    /// <summary>
    /// Применяет трансформации объекта к матрице
    /// </summary>
    /// <param name="transformable2D">Объект, трансформации которого применяются</param>
    /// <param name="mtx">Матрица, к которой применяются трансформации</param>
    public static void Apply(IDTransformable2D transformable, ref DMatrix3x3 mtx)
    {
        DMatrix3x3.Scale(ref mtx, transformable.Scale);
        DMatrix3x3.Translate(ref mtx, transformable.Position);
        DMatrix3x3.Rotate(ref mtx, transformable.Rotation);
    }
}