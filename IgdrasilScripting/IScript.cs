using System.Diagnostics.CodeAnalysis;

namespace IgdrasilEngine.Engine.Scripting;

/// <summary>
/// Интерфейс скрипта с возвращаемым значением TResult
/// </summary>
/// <typeparam name="TResult">Тип возвращаемого значения</typeparam>
public interface IScript<TResult> : IDisposable
{
    /// <summary>
    /// Выполняет скрипт
    /// </summary>
    public void Execute();
    /// <summary>
    /// Выполняет скрипт и возвращает результат
    /// </summary>
    /// <returns>Результат выполнения скрипта</returns>
    public TResult Evaluate();
    /// <summary>
    /// Устанавливает значение в скрипте по ключу
    /// </summary>
    /// <typeparam name="T">Тип значения</typeparam>
    /// <param name="key">Ключ</param>
    /// <param name="value">Значение</param>
    public void SetValue<T>(string key, T value);
    /// <summary>
    /// Удаляет значение из скрипта по ключу
    /// </summary>
    /// <typeparam name="T">Тип значения</typeparam>
    /// <param name="key">Ключ</param>
    public void DeleteValue<T>(string key);
    
    /// <summary>
    /// Получает значение из скрипта по имени
    /// </summary>
    /// <typeparam name="T">Тип значения</typeparam>
    /// <param name="name">Имя значения</param>
    /// <returns>Значение</returns>
    public T? GetValue<T>(string name);
    /// <summary>
    /// Пытается получить значение из скрипта по имени
    /// </summary>
    /// <typeparam name="T">Тип значения</typeparam>
    /// <param name="name">Имя значения</param>
    /// <param name="value">Значение</param>
    /// <returns>Успешность получения значения</returns>
    public bool TryGetValue<T>(string name, [NotNullWhen(true)] out T? value);
    
    /// <summary>
    /// Асинхронно выполняет скрипт
    /// </summary>
    /// <returns>Задача выполнения скрипта</returns>
    public Task ExecuteAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Асинхронно выполняет скрипт и возвращает результат
    /// </summary>
    /// <returns>Результат выполнения скрипта</returns>
    public Task<TResult> EvaluateAsync(CancellationToken cancellationToken = default);
}