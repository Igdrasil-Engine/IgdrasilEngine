using IgdrasilEngine.Engine.Exceptions;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.Runtime.Task.Queues;

internal class TaskQueue : IDisposable
{
    private readonly PriorityQueue<TaskWrapper, TaskPriority> _queue = new();
    private readonly SemaphoreSlim _semaphore;
    private readonly Thread[] _workers;
    private readonly object _lock = new();
    private readonly ILogger _logger;
    private volatile bool _disposed;
    
    public int ActiveTaskCount { get; private set; }
    
    public TaskQueue(int maxThreads, string threadPrefix)
    {
        _logger = Igdrasil.GetLogger($"TaskQueue-{threadPrefix}");
        _semaphore = new SemaphoreSlim(0);
        _workers = new Thread[maxThreads];
        
        for (int i = 0; i < maxThreads; i++)
        {
            _workers[i] = new Thread(WorkerLoop)
            {
                Name = $"{threadPrefix}-{i}",
                IsBackground = true
            };
            _workers[i].Start();
        }
    }
    
    public void Enqueue(ITask task, Action<ITask>? onComplete = null)
    {
        if (_disposed) return;
        
        lock (_lock) _queue.Enqueue(new TaskWrapper(task, onComplete), task.Priority);
        _semaphore.Release();
    }
    
    private void WorkerLoop()
    {
        while (!_disposed)
        {
            try
            {
                _semaphore.Wait();
                
                if (_disposed) break;
                
                TaskWrapper? wrapper = null;
                lock (_lock)
                    if (_queue.TryDequeue(out wrapper, out _)) ActiveTaskCount++;
                
                if (wrapper != null) ExecuteTask(wrapper);
            }
            catch (Exception ex)
            {
                _logger.Error($"TaskQueue worker error: {ex.Message}");
            }
        }
    }
    
    private void ExecuteTask(TaskWrapper wrapper)
    {
        try
        {
            var task = wrapper.Task;
            
            // Check cancellation
            task.CancellationToken?.ThrowIfCancelled();
            
            // Check if can execute
            if (!task.CanExecute())
            {
                // Re-enqueue if not expired
                if (!task.IsExpired()) Enqueue(task, wrapper.OnComplete);
                return;
            }
            
            // Execute
            task.Execute();
            
            // Call completion callback
            wrapper.OnComplete?.Invoke(task);
        }
        catch (TaskCancelledException)
        {
            wrapper.Task.OnCancel();
        }
        catch (Exception ex)
        {
            _logger.Error($"Task execution failed: {ex.Message}");
            throw;
        }
        finally
        {
            lock (_lock)
            {
                ActiveTaskCount--;
            }
        }
    }
    
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        
        // Release all waiting threads
        for (var i = 0; i < _workers.Length; i++)
        {
            _semaphore.Release();
        }
        
        // Wait for all workers to finish
        foreach (var worker in _workers)
        {
            worker.Join(TimeSpan.FromSeconds(5));
        }
        
        _semaphore.Dispose();
    }
    
    private record TaskWrapper(ITask Task, Action<ITask>? OnComplete);
}
