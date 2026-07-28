namespace IgdrasilEngine.Engine.Runtime.Task.Metrics;
/// <summary>
/// Метрики по категориям задач
/// </summary>
public class CategoryMetrics
{
    /// <summary>
    /// Количество выполненных задач
    /// </summary>
    private long _executed;
    /// <summary>
    /// Количество неудачных задач
    /// </summary>
    private long _failed;
    /// <summary>
    /// Количество отменённых задач
    /// </summary>
    private long _cancelled;
    /// <summary>
    /// Общее время выполнения задач в тиках
    /// </summary>
    private long _totalTicks;
    /// <summary>
    /// Количество выполненных задач
    /// </summary>
    public long Executed => _executed;
    /// <summary>
    /// Количество неудачных задач
    /// </summary>
    public long Failed => _failed;
    /// <summary>
    /// Количество отменённых задач
    /// </summary>
    public long Cancelled => _cancelled;
    /// <summary>
    /// Среднее время выполнения задачи
    /// </summary>
    public TimeSpan AverageExecutionTime => 
        _executed > 0 
            ? TimeSpan.FromTicks(_totalTicks / _executed) 
            : TimeSpan.Zero;
    /// <summary>
    /// Регистрирует выполнение задачи
    /// </summary>
    /// <param name="duration">Время выполнения задачи</param>
    /// <param name="success">Флаг успешного выполнения задачи</param>
    internal void RecordExecution(TimeSpan duration, bool success)
    {
        Interlocked.Increment(ref _executed);
        Interlocked.Add(ref _totalTicks, duration.Ticks);
        
        if (!success)
            Interlocked.Increment(ref _failed);
    }
    /// <summary>
    /// Регистрирует отмену задачи
    /// </summary>
    internal void RecordCancellation() => Interlocked.Increment(ref _cancelled);
}
