
using IgdrasilEngine.Editor.Attributes;

using IgdrasilEngine.Engine.Attributes;

using IgdrasilEngine.Engine.Mathematics.Matrices;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Transformables;





/// <summary>
/// Интерфейс для 2D трансформируемых объектов
/// </summary>
public interface IFTransformable2D
{
    /// <summary>
    /// Масштаб объекта
    /// </summary>
    [SerializableField, ShowInInspector] public FVector2 Scale { get; set; }
    /// <summary>
    /// Позиция объекта
    /// </summary>
    [SerializableField, ShowInInspector] public FVector2 Position { get; set; }
    /// <summary>
    /// Поворот объекта в кватернионе
    /// </summary>
    [SerializableField, ShowInInspector] public float Rotation { get; set; }

    /// <summary>
    /// Применяет трансформации объекта к матрице
    /// </summary>
    /// <param name="transformable2D">Объект, трансформации которого применяются</param>
    /// <param name="mtx">Матрица, к которой применяются трансформации</param>
    public static void Apply(IFTransformable2D transformable, ref FMatrix3x3 mtx)
    {
        FMatrix3x3.Scale(ref mtx, transformable.Scale);
        FMatrix3x3.Translate(ref mtx, transformable.Position);
        FMatrix3x3.Rotate(ref mtx, transformable.Rotation);
    }
}