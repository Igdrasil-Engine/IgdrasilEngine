
using IgdrasilEngine.Engine.Bifrost.Enums;

namespace IgdrasilEngine.Engine.Bifrost.Core.Render;

/// <summary>
/// Интерфейс для управления вершинным буфером в OpenGL
/// </summary>
/// <typeparam name="T">Тип данных вершин</typeparam>
public interface IVertexBuffer<T> : IDisposable, IPointable<uint>
{
    /// <summary>
    /// Индекс вершинного буфера
    /// </summary>
    public uint Index { get; set; }
    /// <summary>
    /// Привязывает вершинный буфер к текущему контексту OpenGL
    /// </summary>
    public void Bind();
    /// <summary>
    /// Отвязывает вершинный буфер от текущего контекста OpenGL
    /// </summary>
    public void Unbind();
    /// <summary>
    /// Загружает данные в вершинный буфер
    /// </summary>
    /// <param name="data">Данные для загрузки</param>
    /// <param name="hint">Подсказка по использованию буфера</param>
    public void Load(ReadOnlySpan<T> data, VertexBufferUsage hint);
    /// <summary>
    /// Обновляет данные в вершинном буфере
    /// </summary>
    /// <param name="shift">Смещение для обновления данных</param>
    /// <param name="data">Данные для обновления</param>
    public void Update(uint shift, ReadOnlySpan<T> data);
    /// <summary>
    /// Обновляет все данные в вершинном буфере
    /// </summary>
    /// <param name="data">Данные для обновления</param>
    public void Update(ReadOnlySpan<T> data);
    /// <summary>
    /// Сбрасывает индекс вершинного буфера
    /// </summary>
    public void ResetIndex();
}