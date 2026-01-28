namespace IgdrasilEngine.Engine.Graphics.Buffers;

/// <summary>
/// Буфер для хранения данных графического контекста
/// </summary>
/// <typeparam name="T">Тип данных, хранящихся в буфере</typeparam>
public class Buffer<T>
{
    /// <summary>
    /// Внутреннее хранилище буфера
    /// </summary>
    private readonly Dictionary<string, T> _buffer = [];

    /// <summary>
    /// Доступ к элементам буфера по имени
    /// </summary>
    /// <param name="name">Имя элемента буфера</param>
    /// <returns>Элемент буфера с указанным именем</returns>
    public T this[string name]
    {
        get => _buffer[name];
        protected internal set => _buffer[name] = value;
    }

    /// <summary>
    /// Проверяет, содержит ли буфер элемент с указанным именем
    /// </summary>
    /// <param name="name">Имя элемента буфера</param>
    /// <returns>True, если элемент с указанным именем существует в буфере, иначе False</returns>
    public bool Contains(string name) => _buffer.ContainsKey(name);
    /// <summary>
    /// Удаляет элемент с указанным именем из буфера
    /// </summary>
    /// <param name="name">Имя элемента буфера</param>
    /// <returns>True, если элемент был успешно удален, иначе False</returns>
    protected internal bool Remove(string name) => _buffer.Remove(name);
}