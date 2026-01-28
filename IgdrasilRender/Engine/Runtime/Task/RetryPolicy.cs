namespace IgdrasilEngine.Engine.Runtime.Task;

/// <summary>
/// Политика повторных попыток выполнения задачи
/// </summary>
public class RetryPolicy
{
    /// <summary>
    /// Максимальное количество повторных попыток
    /// </summary>
    public int MaxRetries { get; set; } = 3;
    /// <summary>
    /// Задержка между попытками
    /// </summary>
    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(1);
    /// <summary>
    /// Функция для определения, следует ли повторять попытку при возникновении исключения
    /// </summary>
    public Func<Exception, bool>? ShouldRetry { get; set; }
    /// <summary>
    /// Функция для определения задержки перед следующей попыткой на основе номера попытки
    /// </summary>
    public Func<int, TimeSpan>? BackoffStrategy { get; set; }

    /// <summary>
    /// Стандартная политика повторных попыток
    /// </summary>
    public static RetryPolicy Default => new()
    {
        MaxRetries = 3,
        RetryDelay = TimeSpan.FromSeconds(1)
    };
    
    /// <summary>
    /// Политика с экспоненциальной задержкой между попытками
    /// </summary>
    /// <param name="maxRetries">Максимальное количество повторных попыток</param>
    /// <returns>Политика повторных попыток с экспоненциальной задержкой</returns>
    public static RetryPolicy ExponentialBackoff(int maxRetries = 5) => new()
    {
        MaxRetries = maxRetries,
        BackoffStrategy = attempt => TimeSpan.FromSeconds(1 << attempt)
    };
    
    /// <summary>
    /// Политика повторных попыток для сетевых операций
    /// </summary>
    public static RetryPolicy NetworkRetry => new()
    {
        MaxRetries = 5,
        RetryDelay = TimeSpan.FromSeconds(2),
        ShouldRetry = ex => ex is IOException or TimeoutException,
        BackoffStrategy = attempt => TimeSpan.FromSeconds(System.Math.Min(1 << attempt, 30))
    };
    
    /// <summary>
    /// Получает задержку перед следующей попыткой на основе номера попытки
    /// </summary>
    /// <param name="attempt">Номер попытки</param>
    /// <returns>Задержка перед следующей попыткой</returns>
    public TimeSpan GetDelayForAttempt(int attempt)
    {
        if (BackoffStrategy != null)
            return BackoffStrategy(attempt);
        return RetryDelay;
    }
}
