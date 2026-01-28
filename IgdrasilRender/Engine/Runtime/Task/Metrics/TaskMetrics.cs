using System.Collections.Concurrent;

namespace IgdrasilEngine.Engine.Runtime.Task.Metrics;
/// <summary>
/// Метрики выполнения задач в системе тасков
/// </summary>
public class TaskMetrics
{
    /// <summary>
    /// Общее количество выполненных задач
    /// </summary>
    private long _totalExecuted;
    /// <summary>
    /// Общее количество неудачных выполнений задач
    /// </summary>
    private long _totalFailed;
    /// <summary>
    /// Общее количество отмененных задач
    /// </summary>
    private long _totalCancelled;
    /// <summary>
    /// Общее время выполнения всех задач в тиках
    /// </summary>
    private long _totalExecutionTicks;
    /// <summary>
    /// Метрики по категориям задач
    /// </summary>
    private readonly ConcurrentDictionary<TaskCategory, CategoryMetrics> _categoryMetrics = new();
    /// <summary>
    /// Общее количество выполненных задач
    /// </summary>
    public long TotalExecuted => _totalExecuted;
    /// <summary>
    /// Общее количество неудачных выполнений задач
    /// </summary>
    public long TotalFailed => _totalFailed;
    /// <summary>
    /// Общее количество отмененных задач
    /// </summary>
    public long TotalCancelled => _totalCancelled;
    /// <summary>
    /// Среднее время выполнения задачи
    /// </summary>
    public TimeSpan AverageExecutionTime => 
        _totalExecuted > 0 
            ? TimeSpan.FromTicks(_totalExecutionTicks / _totalExecuted) 
            : TimeSpan.Zero;
    /// <summary>
    /// Метрики по категориям задач
    /// </summary>
    public IReadOnlyDictionary<TaskCategory, CategoryMetrics> CategoryStats => _categoryMetrics;
    /// <summary>
    /// Регистрирует выполнение задачи
    /// </summary>
    /// <param name="task">Задача, выполнение которой регистрируется</param>
    /// <param name="duration">Время выполнения задачи</param>
    /// <param name="success">Флаг успешного выполнения задачи</param>
    internal void RecordExecution(ITask task, TimeSpan duration, bool success)
    {
        Interlocked.Increment(ref _totalExecuted);
        Interlocked.Add(ref _totalExecutionTicks, duration.Ticks);
        
        if (!success)
            Interlocked.Increment(ref _totalFailed);
        
        var categoryMetrics = _categoryMetrics.GetOrAdd(task.Category, _ => new CategoryMetrics());
        categoryMetrics.RecordExecution(duration, success);
    }
    
    /// <summary>
    /// Регистрирует отмену задачи
    /// </summary>
    /// <param name="task">Задача, отмена которой регистрируется</param>
    internal void RecordCancellation(ITask task)
    {
        Interlocked.Increment(ref _totalCancelled);
        
        var categoryMetrics = _categoryMetrics.GetOrAdd(task.Category, _ => new CategoryMetrics());
        categoryMetrics.RecordCancellation();
    }
    /// <summary>
    /// Сбрасывает все метрики
    /// </summary>
    public void Reset()
    {
        _totalExecuted = 0;
        _totalFailed = 0;
        _totalCancelled = 0;
        _totalExecutionTicks = 0;
        _categoryMetrics.Clear();
    }
}
