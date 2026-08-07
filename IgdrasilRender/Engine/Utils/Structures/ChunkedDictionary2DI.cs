

using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Utils.Structures;

/// <summary>
/// 2D словарь с поддержкой чанков для целочисленных координат (IVector2).
/// Использует целочисленное разделение пространства на чанки для хранения целочисленных данных.
/// Позволяет переопределять размер сетки и автоматически перестраивает структуру при изменении.
/// </summary>
/// <typeparam name="T">Тип значений, хранящихся в словаре</typeparam>
public class ChunkedDictionary2DI<T> : ChunkedDictionary<IVector2, IVector2, IVector2, T>
{
    /// <summary>
    /// Размер каждой ячейки сетки (размер одного чанка) в целочисленных координатах.
    /// Определяет, как разделяется 2D целочисленное пространство на чанки.
    /// </summary>
    private IVector2 _gridSize = new(1, 1);

    /// <summary>
    /// Получает или устанавливает размер сетки (размер каждой ячейки в целочисленных координатах).
    /// При установке нового значения автоматически перестраивает структуру.
    /// Это поле сериализуемо и видимо в инспекторе редактора.
    /// </summary>
    [SerializableField, ShowInInspector]
    public IVector2 GridSize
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
    /// Объединяет целочисленные координаты чанка и локальные целочисленные координаты в глобальную 2D позицию.
    /// Формула: globalPos = chunkCoord * gridSize + localCoord
    /// </summary>
    /// <param name="global">Целочисленные координаты чанка</param>
    /// <param name="local">Локальные целочисленные координаты в пределах чанка</param>
    /// <returns>Глобальная 2D целочисленная позиция</returns>
    protected override IVector2 Merge(IVector2 global, IVector2 local) =>
        new(
            global.X * GridSize.X + local.X,
            global.Y * GridSize.Y + local.Y
        );

    /// <summary>
    /// Разделяет глобальную целочисленную 2D позицию на координаты чанка и локальные координаты.
    /// Целая часть деления становится координатой чанка, остаток - локальной координатой в пределах чанка.
    /// </summary>
    /// <param name="key">Глобальная целочисленная 2D позиция</param>
    /// <returns>Кортеж с координатами чанка и локальными целочисленными координатами</returns>
    protected override (IVector2 global, IVector2 local) Split(IVector2 key) =>
    (
        new IVector2(
            key.X / GridSize.X, 
            key.Y / GridSize.Y
        ),
        new IVector2(
            key.X % GridSize.X,
            key.Y % GridSize.Y
        )
    );
}