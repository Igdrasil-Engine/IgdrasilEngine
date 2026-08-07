using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Boxes;

namespace IgdrasilEngine.Engine.Tilemap;

/// <summary>
/// Класс, представляющий тайл в тайлмапе.
/// </summary>
public class Tile
{
    /// <summary>
    /// Имя текстуры тайла.
    /// </summary>
    [SerializableField] [ShowInInspector] public readonly string TextureName;
    /// <summary>
    /// UV координаты тайла.
    /// </summary>
    [SerializableField] [ShowInInspector] public readonly FBox2 UV;
    /// <summary>
    /// Создает новый тайл с указанной текстурой и UV координатами.
    /// </summary>
    /// <param name="textureName">Имя текстуры тайла.</param>
    /// <param name="uv">UV координаты тайла.</param>
    public Tile(string textureName, FBox2 uv)
    {
        TextureName = textureName;
        UV = uv;
    }
    /// <summary>
    /// Создает новый тайл с указанной текстурой и UV координатами по умолчанию (0,0)-(1,1).
    /// </summary>
    /// <param name="textureName">Имя текстуры тайла.</param>
    public Tile(string textureName)
    {
        TextureName = textureName;
        UV = new FBox2(0, 0, 1, 1);
    }
    /// <summary>
    /// Возвращает идентификатор материала тайла.
    /// </summary>
    /// <returns>Идентификатор материала.</returns>
    public virtual int MaterialId() => 0;
}