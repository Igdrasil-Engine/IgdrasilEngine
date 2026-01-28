namespace IgdrasilEngine.Engine.Scripting;

/// <summary>
/// Интерфейс контекста выполнения скриптов
/// </summary>
public interface IScriptContext : IDisposable
{
    /// <summary>
    /// Уникальный идентификатор контекста
    /// </summary>
    string ContextId { get; }
    
    /// <summary>
    /// Получает значение из контекста
    /// </summary>
    /// <typeparam name="T">Тип значения</typeparam>
    /// <param name="key">Ключ</param>
    /// <returns>Значение или null</returns>
    T? GetValue<T>(string key);
    
    /// <summary>
    /// Устанавливает значение в контексте
    /// </summary>
    /// <typeparam name="T">Тип значения</typeparam>
    /// <param name="key">Ключ</param>
    /// <param name="value">Значение</param>
    void SetValue<T>(string key, T value);
    
    /// <summary>
    /// Удаляет значение из контекста
    /// </summary>
    /// <param name="key">Ключ</param>
    /// <returns>true если значение было удалено</returns>
    bool RemoveValue(string key);
    
    /// <summary>
    /// Проверяет наличие значения в контексте
    /// </summary>
    /// <param name="key">Ключ</param>
    /// <returns>true если значение существует</returns>
    bool ContainsKey(string key);
    
    /// <summary>
    /// Очищает все значения из контекста
    /// </summary>
    void Clear();
    
    /// <summary>
    /// Получает все ключи контекста
    /// </summary>
    IEnumerable<string> Keys { get; }
}
