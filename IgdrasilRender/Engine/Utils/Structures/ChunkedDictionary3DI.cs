

using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Utils.Structures;

/// <summary>
/// 3D словарь с поддержкой чанков для целочисленных координат (IVector3).
/// Использует целочисленное разделение 3D пространства на чанки для хранения целочисленных данных.
/// Позволяет переопределять размер сетки и автоматически перестраивает структуру при изменении.
/// </summary>
/// <typeparam name="T">Тип значений, хранящихся в словаре</typeparam>
public class ChunkedDictionary3DI<T> : ChunkedDictionary<IVector3, IVector3, IVector3, T>
{
    /// <summary>
    /// Размер каждой ячейки сетки (размер одного чанка) в целочисленных координатах.
    /// Определяет, как разделяется 3D целочисленное пространство на чанки по всем трём осям.
    /// </summary>
    private IVector3 _gridSize = new(1, 1, 1);

    /// <summary>
    /// Получает или устанавливает размер сетки (размер каждой ячейки в целочисленных координатах).
    /// При установке нового значения автоматически перестраивает структуру.
    /// Это поле сериализуемо и видимо в инспекторе редактора.
    /// </summary>
    [SerializableField, ShowInInspector]
    public IVector3 GridSize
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
    /// Объединяет целочисленные координаты чанка и локальные целочисленные координаты в глобальную 3D позицию.
    /// Формула: globalPos = chunkCoord * gridSize + localCoord
    /// </summary>
    /// <param name="global">Целочисленные координаты чанка</param>
    /// <param name="local">Локальные целочисленные координаты в пределах чанка</param>
    /// <returns>Глобальная 3D целочисленная позиция</returns>
    protected override IVector3 Merge(IVector3 global, IVector3 local) =>
        new(
            global.X * GridSize.X + local.X,
            global.Y * GridSize.Y + local.Y,
            global.Z * GridSize.Z + local.Z
        );

    /// <summary>
    /// Разделяет глобальную целочисленную 3D позицию на координаты чанка и локальные координаты.
    /// Целая часть деления становится координатой чанка, остаток - локальной координатой в пределах чанка.
    /// </summary>
    /// <param name="key">Глобальная целочисленная 3D позиция</param>
    /// <returns>Кортеж с координатами чанка и локальными целочисленными координатами</returns>
    protected override (IVector3 global, IVector3 local) Split(IVector3 key) =>
    (
        new IVector3(
            key.X / GridSize.X, 
            key.Y / GridSize.Y, 
            key.Z / GridSize.Z
        ),
        new IVector3(
            key.X % GridSize.X,
            key.Y % GridSize.Y,
            key.Z % GridSize.Z
        )
    );
}