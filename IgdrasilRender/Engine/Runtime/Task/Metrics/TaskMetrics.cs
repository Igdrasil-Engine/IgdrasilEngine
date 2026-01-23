using System.Collections.Concurrent;

namespace IgdrasilEngine.Engine.Runtime.Task.Metrics;

public class TaskMetrics
{
    private long _totalExecuted;
    private long _totalFailed;
    private long _totalCancelled;
    private long _totalExecutionTicks;
    private readonly ConcurrentDictionary<TaskCategory, CategoryMetrics> _categoryMetrics = new();
    
    public long TotalExecuted => _totalExecuted;
    public long TotalFailed => _totalFailed;
    public long TotalCancelled => _totalCancelled;
    public TimeSpan AverageExecutionTime => 
        _totalExecuted > 0 
            ? TimeSpan.FromTicks(_totalExecutionTicks / _totalExecuted) 
            : TimeSpan.Zero;
    
    public IReadOnlyDictionary<TaskCategory, CategoryMetrics> CategoryStats => _categoryMetrics;
    
    internal void RecordExecution(ITask task, TimeSpan duration, bool success)
    {
        Interlocked.Increment(ref _totalExecuted);
        Interlocked.Add(ref _totalExecutionTicks, duration.Ticks);
        
        if (!success)
            Interlocked.Increment(ref _totalFailed);
        
        var categoryMetrics = _categoryMetrics.GetOrAdd(task.Category, _ => new CategoryMetrics());
        categoryMetrics.RecordExecution(duration, success);
    }
    
    internal void RecordCancellation(ITask task)
    {
        Interlocked.Increment(ref _totalCancelled);
        
        var categoryMetrics = _categoryMetrics.GetOrAdd(task.Category, _ => new CategoryMetrics());
        categoryMetrics.RecordCancellation();
    }
    
    public void Reset()
    {
        _totalExecuted = 0;
        _totalFailed = 0;
        _totalCancelled = 0;
        _totalExecutionTicks = 0;
        _categoryMetrics.Clear();
    }
}
