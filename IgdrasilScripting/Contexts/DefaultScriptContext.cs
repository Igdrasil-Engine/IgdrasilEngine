using IgdrasilEngine.Engine.Scripting;

namespace IgdrasilEngine.Engine.Contexts;

/// <summary>
/// Контекст выполнения скриптов по умолчанию
/// </summary>
public class DefaultScriptContext : IScriptContext
{
    /// <summary>
    /// Хранилище значений контекста выполнения скриптов.
    /// </summary>
    private readonly Dictionary<string, object?> _values = new();

    /// <summary>
    /// Уникальный идентификатор контекста выполнения скриптов.
    /// </summary>
    public string ContextId { get; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Получает значение из контекста выполнения скриптов по ключу.
    /// </summary>
    /// <typeparam name="T">Тип значения.</typeparam>
    /// <param name="key">Ключ значения.</param>
    /// <returns>Значение по ключу или значение по умолчанию, если ключ не найден.</returns>
    public T? GetValue<T>(string key) =>
        _values.TryGetValue(key, out var value) ? (T?)value : default;

    /// <summary>
    /// Устанавливает значение в контекст выполнения скриптов по ключу.
    /// </summary>
    /// <typeparam name="T">Тип значения.</typeparam>
    /// <param name="key">Ключ значения.</param>
    /// <param name="value">Значение для установки.</param>
    public void SetValue<T>(string key, T value) =>
        _values[key] = value;

    /// <summary>
    /// Удаляет значение из контекста выполнения скриптов по ключу.
    /// </summary>
    /// <param name="key">Ключ значения.</param>
    /// <returns>True если значение было успешно удалено, иначе false.</returns>
    public bool RemoveValue(string key) => _values.Remove(key);
    /// <summary>
    /// Проверяет наличие ключа в контексте выполнения скриптов.
    /// </summary>
    /// <param name="key">Ключ значения.</param>
    /// <returns>True если ключ существует, иначе false.</returns>
    public bool ContainsKey(string key) => _values.ContainsKey(key);

    /// <summary>
    /// Очищает все значения из контекста выполнения скриптов.
    /// </summary>
    public void Clear() => _values.Clear();

    /// <summary>
    /// Получает перечисление всех ключей в контексте выполнения скриптов.
    /// </summary>
    public IEnumerable<string> Keys => _values.Keys;

    /// <summary>
    /// Освобождает ресурсы, используемые контекстом выполнения скриптов.
    /// </summary>
    public void Dispose() => _values.Clear();
}