

using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Utils.Structures;

/// <summary>
/// 3D словарь с поддержкой чанков для хранения данных в 3D сетке с вещественными координатами (FVector3).
/// Использует целочисленные координаты чанков (IVector3) для эффективного разделения 3D пространства.
/// Позволяет переопределять размер сетки и автоматически перестраивает структуру при изменении.
/// </summary>
/// <typeparam name="T">Тип значений, хранящихся в словаре</typeparam>
public class ChunkedDictionary3D<T> : ChunkedDictionary<FVector3, IVector3, FVector3, T>
{
    /// <summary>
    /// Размер каждой ячейки сетки в 3D пространстве.
    /// Определяет, как разделяется пространство на чанки по всем трём осям.
    /// </summary>
    private FVector3 _gridSize = new(1, 1, 1);

    /// <summary>
    /// Получает или устанавливает размер сетки (размер каждой ячейки).
    /// При установке нового значения автоматически перестраивает структуру.
    /// Это поле сериализуемо и видимо в инспекторе редактора.
    /// </summary>
    [SerializableField, ShowInInspector]
    public FVector3 GridSize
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
    /// Объединяет целочисленные координаты чанка и вещественные локальные координаты в глобальную 3D позицию.
    /// Формула: globalPos = (chunkCoord + localCoord) * gridSize
    /// </summary>
    /// <param name="global">Целочисленные координаты чанка</param>
    /// <param name="local">Вещественные локальные координаты в пределах чанка [0, 1)</param>
    /// <returns>Глобальная 3D позиция в пространстве</returns>
    protected override FVector3 Merge(IVector3 global, FVector3 local) =>
        new(
            (global.X + local.X) * GridSize.X,
            (global.Y + local.Y) * GridSize.Y,
            (global.Z + local.Z) * GridSize.Z
        );

    /// <summary>
    /// Разделяет глобальную 3D позицию на координаты чанка и локальные координаты.
    /// Целая часть становится координатой чанка, дробная - локальной координатой в пределах чанка.
    /// </summary>
    /// <param name="key">Глобальная 3D позиция</param>
    /// <returns>Кортеж с координатами чанка и локальными координатами</returns>
    protected override (IVector3 global, FVector3 local) Split(FVector3 key)
    {
        var x = key.X / GridSize.X;
        var y = key.Y / GridSize.Y;
        var z = key.Z / GridSize.Z;
        var cx = (int)x;
        var cy = (int)y;
        var cz = (int)z;
        return (
            new IVector3(cx, cy, cz),
            new FVector3(x - cx, y - cy, z - cz)
        );
    }
}