using System.Runtime.CompilerServices;

namespace IgdrasilEngine.Engine.Runtime.Task.Awaiters;

public class TaskAwaiter : INotifyCompletion
{
    private readonly ManualResetEventSlim _completionEvent = new(false);
    private Exception? _exception;
    
    public bool IsCompleted { get; private set; }
    
    public void OnCompleted(Action continuation)
    {
        if (IsCompleted)
        {
            continuation();
        }
        else
        {
            ThreadPool.QueueUserWorkItem(_ =>
            {
                _completionEvent.Wait();
                continuation();
            });
        }
    }
    
    public void GetResult()
    {
        if (!IsCompleted)
            _completionEvent.Wait();
        
        if (_exception != null)
            throw _exception;
    }
    
    public TaskAwaiter GetAwaiter() => this;
    
    internal void SetComplete()
    {
        IsCompleted = true;
        _completionEvent.Set();
    }
    
    internal void SetException(Exception exception)
    {
        _exception = exception;
        IsCompleted = true;
        _completionEvent.Set();
    }
}
