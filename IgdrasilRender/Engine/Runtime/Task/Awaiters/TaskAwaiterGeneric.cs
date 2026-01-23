using System.Runtime.CompilerServices;

namespace IgdrasilEngine.Engine.Runtime.Task.Awaiters;

public class TaskAwaiter<T> : INotifyCompletion
{
    private readonly ManualResetEventSlim _completionEvent = new(false);
    private T? _result;
    private Exception? _exception;
    
    public bool IsCompleted { get; private set; }
    
    public T Result
    {
        get
        {
            if (!IsCompleted)
                _completionEvent.Wait();
            
            if (_exception != null)
                throw _exception;
            
            return _result!;
        }
    }
    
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
    
    public T GetResult()
    {
        if (_exception != null)
            throw _exception;
        
        return _result!;
    }
    
    public TaskAwaiter<T> GetAwaiter() => this;
    
    internal void SetResult(T result)
    {
        _result = result;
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
