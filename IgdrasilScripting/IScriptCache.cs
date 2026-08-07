namespace IgdrasilEngine.Engine.Scripting;

/// <summary>
/// Интерфейс для кеширования скомпилированных скриптов
/// </summary>
/// <typeparam name="TResult">Тип возвращаемого значения скрипта</typeparam>
public interface IScriptCache<TResult>
{
    /// <summary>
    /// Пытается получить скомпилированный скрипт из кеша
    /// </summary>
    /// <param name="scriptHash">Хеш скрипта</param>
    /// <param name="script">Найденный скрипт</param>
    /// <returns>true если скрипт найден в кеше</returns>
    bool TryGetCached(string scriptHash, out IScript<TResult>? script);
    
    /// <summary>
    /// Добавляет скомпилированный скрипт в кеш
    /// </summary>
    /// <param name="scriptHash">Хеш скрипта</param>
    /// <param name="script">Скрипт для кеширования</param>
    void Cache(string scriptHash, IScript<TResult> script);
    
    /// <summary>
    /// Удаляет скрипт из кеша
    /// </summary>
    /// <param name="scriptHash">Хеш скрипта</param>
    /// <returns>true если скрипт был удален</returns>
    bool Remove(string scriptHash);
    
    /// <summary>
    /// Проверяет наличие скрипта в кеше
    /// </summary>
    /// <param name="scriptHash">Хеш скрипта</param>
    /// <returns>true если скрипт есть в кеше</returns>
    bool Contains(string scriptHash);
    
    /// <summary>
    /// Очищает весь кеш
    /// </summary>
    void Clear();
    
    /// <summary>
    /// Получает количество закешированных скриптов
    /// </summary>
    int CachedCount { get; }
}
