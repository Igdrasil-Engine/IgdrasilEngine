namespace IgdrasilEngine.Engine.Scripting;

/// <summary>
/// Интерфейс для отладки скриптов
/// </summary>
public interface IScriptDebugger
{
    /// <summary>
    /// Включает/отключает режим отладки
    /// </summary>
    bool IsEnabled { get; set; }
    
    /// <summary>
    /// Получает информацию о последней ошибке
    /// </summary>
    ScriptError? LastError { get; }
    
    /// <summary>
    /// Получает историю ошибок
    /// </summary>
    IReadOnlyList<ScriptError> ErrorHistory { get; }
    
    /// <summary>
    /// Подписывается на события ошибок
    /// </summary>
    event EventHandler<ScriptErrorEventArgs>? OnScriptError;
    
    /// <summary>
    /// Логирует информацию для отладки
    /// </summary>
    /// <param name="message">Сообщение</param>
    void LogDebugInfo(string message);
    
    /// <summary>
    /// Очищает историю ошибок
    /// </summary>
    void ClearHistory();
}

/// <summary>
/// Информация об ошибке скрипта
/// </summary>
public record ScriptError
{
    /// <summary>
    /// Сообщение об ошибке
    /// </summary>
    public string Message { get; init; } = string.Empty;
    
    /// <summary>
    /// Stack trace
    /// </summary>
    public string? StackTrace { get; init; }
    
    /// <summary>
    /// Исходный текст скрипта (при доступности)
    /// </summary>
    public string? ScriptSource { get; init; }
    
    /// <summary>
    /// Номер строки ошибки (при доступности)
    /// </summary>
    public int? LineNumber { get; init; }
    
    /// <summary>
    /// Номер колонки ошибки (при доступности)
    /// </summary>
    public int? ColumnNumber { get; init; }
    
    /// <summary>
    /// Время возникновения ошибки
    /// </summary>
    public DateTime OccurredAt { get; init; }
    
    /// <summary>
    /// Тип ошибки
    /// </summary>
    public ScriptErrorType ErrorType { get; init; }
}

/// <summary>
/// Тип ошибки скрипта
/// </summary>
public enum ScriptErrorType
{
    /// <summary>
    /// Ошибка компиляции
    /// </summary>
    Compilation,
    
    /// <summary>
    /// Ошибка выполнения
    /// </summary>
    Runtime,
    
    /// <summary>
    /// Ошибка типов
    /// </summary>
    TypeError,
    
    /// <summary>
    /// Ошибка регистрации
    /// </summary>
    RegistrationError,
    
    /// <summary>
    /// Другая ошибка
    /// </summary>
    Other
}

/// <summary>
/// Аргументы события ошибки скрипта
/// </summary>
public class ScriptErrorEventArgs : EventArgs
{
    /// <summary>
    /// Информация об ошибке
    /// </summary>
    public ScriptError Error { get; init; }
    
    /// <summary>
    /// Обработана ли ошибка
    /// </summary>
    public bool Handled { get; set; }
}
