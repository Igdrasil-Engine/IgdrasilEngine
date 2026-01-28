namespace IgdrasilEngine.Engine.Scripting;

/// <summary>
/// Интерфейс для профилирования производительности скриптов
/// </summary>
public interface IScriptEngineProfiler
{
    /// <summary>
    /// Получает статистику компиляции скрипта
    /// </summary>
    /// <param name="scriptHash">Хеш скрипта</param>
    /// <returns>Информация о компиляции</returns>
    CompilationStatistics? GetCompilationStats(string scriptHash);
    
    /// <summary>
    /// Получает статистику выполнения скрипта
    /// </summary>
    /// <param name="scriptHash">Хеш скрипта</param>
    /// <returns>Информация о выполнении</returns>
    ExecutionStatistics? GetExecutionStats(string scriptHash);
    
    /// <summary>
    /// Получает общую статистику
    /// </summary>
    /// <returns>Общая статистика</returns>
    ProfilerStatistics GetTotalStats();
    
    /// <summary>
    /// Сбрасывает накопленную статистику
    /// </summary>
    void Reset();
}

/// <summary>
/// Статистика компиляции скрипта
/// </summary>
public record CompilationStatistics
{
    /// <summary>
    /// Время компиляции в миллисекундах
    /// </summary>
    public long ElapsedMilliseconds { get; init; }
    
    /// <summary>
    /// Дата/время компиляции
    /// </summary>
    public DateTime CompiledAt { get; init; }
    
    /// <summary>
    /// Была ли успешной компиляция
    /// </summary>
    public bool Success { get; init; }
    
    /// <summary>
    /// Сообщение об ошибке при неудачной компиляции
    /// </summary>
    public string? ErrorMessage { get; init; }
}

/// <summary>
/// Статистика выполнения скрипта
/// </summary>
public record ExecutionStatistics
{
    /// <summary>
    /// Количество вызовов
    /// </summary>
    public long InvocationCount { get; init; }
    
    /// <summary>
    /// Среднее время выполнения в миллисекундах
    /// </summary>
    public double AverageMilliseconds { get; init; }
    
    /// <summary>
    /// Минимальное время выполнения в миллисекундах
    /// </summary>
    public long MinMilliseconds { get; init; }
    
    /// <summary>
    /// Максимальное время выполнения в миллисекундах
    /// </summary>
    public long MaxMilliseconds { get; init; }
    
    /// <summary>
    /// Количество ошибок при выполнении
    /// </summary>
    public long ErrorCount { get; init; }
}

/// <summary>
/// Общая статистика профилера
/// </summary>
public record ProfilerStatistics
{
    /// <summary>
    /// Общее количество скомпилированных скриптов
    /// </summary>
    public int TotalCompiledScripts { get; init; }
    
    /// <summary>
    /// Общее количество выполненных скриптов
    /// </summary>
    public long TotalExecutions { get; init; }
    
    /// <summary>
    /// Общее количество ошибок
    /// </summary>
    public long TotalErrors { get; init; }
    
    /// <summary>
    /// Общее время компиляции
    /// </summary>
    public long TotalCompilationMs { get; init; }
    
    /// <summary>
    /// Общее время выполнения
    /// </summary>
    public long TotalExecutionMs { get; init; }
}
