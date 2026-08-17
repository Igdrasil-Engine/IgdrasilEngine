

using IgdrasilEngine.Engine.Bifrost.Enums;

namespace IgdrasilEngine.Engine.Bifrost.Core.Render;

/// <summary>
/// Интерфейс для управления атрибутами вершин в OpenGL
/// </summary>
public interface IVertexAttributes : IDisposable, IPointable<uint>
{
    /// <summary>
    /// Добавляет атрибут вершины с заданными параметрами
    /// </summary>
    /// <param name="index">Индекс атрибута вершины</param>
    /// <param name="size">Количество компонентов атрибута</param>
    /// <param name="type">Тип данных атрибута</param>
    /// <param name="normalized">Флаг нормализации данных</param>
    /// <param name="stride">Шаг между атрибутами в байтах</param>
    /// <param name="offset">Смещение атрибута в байтах</param>
    public void AddAttribute(uint index, int size,
        VertexAttributePointerType type,
        bool normalized, uint stride, int offset);

    /// <summary>
    /// Привязывает атрибуты вершин к текущему контексту OpenGL
    /// </summary>
    public void Bind();
    /// <summary>
    /// Отвязывает атрибуты вершин от текущего контекста OpenGL
    /// </summary>
    public void Unbind();
    /// <summary>
    /// Включает атрибут вершины по индексу
    /// </summary>
    /// <param name="index">Индекс атрибута вершины</param>
    public bool EnableAttribute(uint index);
    /// <summary>
    /// Отключает атрибут вершины по индексу
    /// </summary>
    /// <param name="index">Индекс атрибута вершины</param>
    /// <returns>Статус успешности операции</returns>
    public bool DisableAttribute(uint index);
}