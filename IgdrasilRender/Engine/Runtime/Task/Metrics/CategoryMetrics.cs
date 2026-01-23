namespace IgdrasilEngine.Engine.Runtime.Task.Metrics;

public class CategoryMetrics
{
    private long _executed;
    private long _failed;
    private long _cancelled;
    private long _totalTicks;
    
    public long Executed => _executed;
    public long Failed => _failed;
    public long Cancelled => _cancelled;
    public TimeSpan AverageExecutionTime => 
        _executed > 0 
            ? TimeSpan.FromTicks(_totalTicks / _executed) 
            : TimeSpan.Zero;
    
    internal void RecordExecution(TimeSpan duration, bool success)
    {
        Interlocked.Increment(ref _executed);
        Interlocked.Add(ref _totalTicks, duration.Ticks);
        
        if (!success)
            Interlocked.Increment(ref _failed);
    }
    
    internal void RecordCancellation()
    {
        Interlocked.Increment(ref _cancelled);
    }
}
