using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Graphics.Structures;

/// <summary>
/// Структура вершины для рендеринга
/// </summary>
/// <param name="position">Позиция вершины</param>
/// <param name="uv">Текстурные координаты вершины</param>
/// <param name="material">Идентификатор материала вершины</param>
public struct Vertex(FVector3 position, FVector2 uv, int material = 0)
{
    /// <summary>
    /// Позиция вершины
    /// </summary>
    [SerializableField] public FVector3 Position = position;
    /// <summary>
    /// Текстурные координаты вершины
    /// </summary>
    [SerializableField] public FVector2 UV = uv;
    /// <summary>
    /// Идентификатор материала вершины
    /// </summary>
    [SerializableField] public int Material = material;
    /// <summary>
    /// Создает вершину с нулевыми координатами и материалом по умолчанию
    /// </summary>
    public Vertex() : this(FVector3.Zero, FVector2.Zero) { }
    /// <summary>
    /// Загружает данные вершины в массив
    /// </summary>
    /// <param name="data">Массив данных для загрузки</param>
    /// <param name="position">Позиция в массиве для загрузки данных</param>
    public readonly void Load(float[] data, int position)
    {
        var pos = position * 6;
        data[pos] = Position.X;
        data[pos + 1] = Position.Y;
        data[pos + 2] = Position.Z;
        data[pos + 3] = UV.X;
        data[pos + 4] = UV.Y;
        data[pos + 5] = Material;
    }
}