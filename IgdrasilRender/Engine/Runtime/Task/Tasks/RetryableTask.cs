namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

public class RetryableTask : ITask
{
    private readonly ITask _innerTask;
    private readonly RetryPolicy _retryPolicy;
    private int _attemptCount;
    
    public string Name 
    { 
        get => _innerTask.Name; 
        set => _innerTask.Name = value; 
    }
    public bool NeedWait => _innerTask.NeedWait;
    public TaskPriority Priority => _innerTask.Priority;
    public TaskCategory Category => _innerTask.Category;
    public CancellationToken? CancellationToken => _innerTask.CancellationToken;
    
    public int AttemptCount => _attemptCount;
    
    public RetryableTask(ITask innerTask, RetryPolicy? retryPolicy = null)
    {
        _innerTask = innerTask;
        _retryPolicy = retryPolicy ?? RetryPolicy.Default;
    }
    
    public void Execute()
    {
        while (true)
        {
            try
            {
                _attemptCount++;
                _innerTask.Execute();
                return; // Success
            }
            catch (Exception ex)
            {
                // Check if should retry
                if (_attemptCount >= _retryPolicy.MaxRetries)
                    throw;
                
                if (_retryPolicy.ShouldRetry?.Invoke(ex) == false)
                    throw;
                
                // Wait before retry
                var delay = _retryPolicy.GetDelayForAttempt(_attemptCount);
                Thread.Sleep(delay);
            }
        }
    }
    
    public bool CanExecute() => _innerTask.CanExecute();
    public bool IsExpired() => _innerTask.IsExpired();
    public void OnCancel() => _innerTask.OnCancel();
}
