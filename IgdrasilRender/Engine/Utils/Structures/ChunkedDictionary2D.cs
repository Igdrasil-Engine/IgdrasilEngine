

using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Utils.Structures;

/// <summary>
/// 2D словарь с поддержкой чанков для хранения данных в 2D сетке с вещественными координатами (FVector2).
/// Использует целочисленные координаты чанков (IVector2) для эффективного разделения пространства.
/// Позволяет переопределять размер сетки и автоматически перестраивает структуру при изменении.
/// </summary>
/// <typeparam name="T">Тип значений, хранящихся в словаре</typeparam>
public class ChunkedDictionary2D<T> : ChunkedDictionary<FVector2, IVector2, FVector2, T>
{
    /// <summary>
    /// Размер каждой ячейки сетки в 2D пространстве.
    /// Определяет, как разделяется пространство на чанки.
    /// </summary>
    private FVector2 _gridSize = new(1, 1);

    /// <summary>
    /// Получает или устанавливает размер сетки (размер каждой ячейки).
    /// При установке нового значения автоматически перестраивает структуру.
    /// Это поле сериализуемо и видимо в инспекторе редактора.
    /// </summary>
    [SerializableField, ShowInInspector]
    public FVector2 GridSize
    {
        get => _gridSize;
        set
        {
            var buffer = this.ToList();
            Clear();
            _gridSize = value;
            buffer.ForEach(pair => Add(pair.Key, pair.Value));
        }
    }
    
    /// <summary>
    /// Объединяет целочисленные координаты чанка и вещественные локальные координаты в глобальную 2D позицию.
    /// Формула: globalPos = (chunkCoord + localCoord) * gridSize
    /// </summary>
    /// <param name="global">Целочисленные координаты чанка</param>
    /// <param name="local">Вещественные локальные координаты в пределах чанка [0, 1)</param>
    /// <returns>Глобальная 2D позиция в пространстве</returns>
    protected override FVector2 Merge(IVector2 global, FVector2 local) =>
        new(
            (global.X + local.X) * GridSize.X,
            (global.Y + local.Y) * GridSize.Y
        );

    /// <summary>
    /// Разделяет глобальную 2D позицию на координаты чанка и локальные координаты.
    /// Целая часть становится координатой чанка, дробная - локальной координатой в пределах чанка.
    /// </summary>
    /// <param name="key">Глобальная 2D позиция</param>
    /// <returns>Кортеж с координатами чанка и локальными координатами</returns>
    protected override (IVector2 global, FVector2 local) Split(FVector2 key)
    {
        var x = key.X / GridSize.X;
        var y = key.Y / GridSize.Y;
        var cx = (int)x;
        var cy = (int)y;
        return (
            new IVector2(cx, cy),
            new FVector2(x - cx, y - cy)
        );
    }
}