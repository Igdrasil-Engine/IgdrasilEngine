using System.Diagnostics;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.Runtime.Task.Queues;

internal class RenderTaskQueue : IDisposable
{
    private readonly Queue<TaskWrapper> _queue = new();
    private readonly List<ITask> _skippedTasks = new();
    private readonly PriorityQueue<TaskWrapper, TaskPriority> _priorityQueue = new();
    private readonly SemaphoreSlim _semaphore;
    private readonly Thread[] _workers;
    private readonly object _lock = new();
    private volatile bool _disposed;
    private volatile bool _isMultiThreaded;
    private static ILogger? _logger;
    
    public int ActiveTaskCount { get; private set; }
    public bool IsMultiThreaded => _isMultiThreaded;
    
    public RenderTaskQueue(bool multiThreaded, int maxThreads = 1)
    {
        _logger = Igdrasil.GetLogger("TaskQueue-Render");
        _isMultiThreaded = multiThreaded;
        
        if (_isMultiThreaded)
        {
            _semaphore = new SemaphoreSlim(0);
            _workers = new Thread[maxThreads];
            
            for (int i = 0; i < maxThreads; i++)
            {
                _workers[i] = new Thread(WorkerLoop)
                {
                    Name = $"Render-{i}",
                    IsBackground = true
                };
                _workers[i].Start();
            }
        }
        else
        {
            _semaphore = new SemaphoreSlim(0);
            _workers = Array.Empty<Thread>();
        }
    }
    
    public void Enqueue(ITask task, Action<ITask>? onComplete = null)
    {
        if (_disposed) return;
        
        lock (_lock)
        {
            if (_isMultiThreaded)
            {
                _priorityQueue.Enqueue(new TaskWrapper(task, onComplete), task.Priority);
                _semaphore.Release();
            }
            else
            {
                _queue.Enqueue(new TaskWrapper(task, onComplete));
            }
        }
    }
    
    public void ProcessSingleThreaded()
    {
        if (_isMultiThreaded)
        {
            throw new InvalidOperationException("Cannot call ProcessSingleThreaded on a multi-threaded render queue");
        }
        
        lock (_lock)
        {
            while (_queue.TryDequeue(out var wrapper))
            {
                if (wrapper.Task.IsExpired()) continue;
                
                if (wrapper.Task.CanExecute())
                {
                    ExecuteTaskOnCurrentThread(wrapper);
                }
                else
                {
                    _skippedTasks.Add(wrapper.Task);
                }
            }
            
            // Re-enqueue skipped tasks
            foreach (var task in _skippedTasks)
            {
                _queue.Enqueue(new TaskWrapper(task, null));
            }
            _skippedTasks.Clear();
        }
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
                {
                    if (_priorityQueue.TryDequeue(out wrapper, out _))
                    {
                        ActiveTaskCount++;
                    }
                }
                
                if (wrapper != null)
                {
                    ExecuteTask(wrapper);
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"RenderTaskQueue worker error: {ex.Message}");
            }
        }
    }
    
    private void ExecuteTaskOnCurrentThread(TaskWrapper wrapper)
    {
        try
        {
            var task = wrapper.Task;
            
            // Check cancellation
            task.CancellationToken?.ThrowIfCancelled();
            
            // Execute
            var stopwatch = Stopwatch.StartNew();
            task.Execute();
            stopwatch.Stop();
            
            // Call completion callback
            wrapper.OnComplete?.Invoke(task);
        }
        catch (TaskCancelledException)
        {
            // Task was cancelled, just ignore
            wrapper.Task.OnCancel();
        }
        catch (Exception ex)
        {
            _logger.Error($"Render task execution error: {ex.Message}");
            throw;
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
                if (!task.IsExpired())
                {
                    Enqueue(task, wrapper.OnComplete);
                }
                return;
            }
            
            // Execute
            task.Execute();
            
            // Call completion callback
            wrapper.OnComplete?.Invoke(task);
        }
        catch (TaskCancelledException)
        {
            // Task was cancelled, just ignore
            wrapper.Task.OnCancel();
        }
        catch (Exception ex)
        {
            _logger.Error($"Render task execution error: {ex.Message}");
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
    
    public void SwitchMode(bool multiThreaded, int maxThreads = 1)
    {
        if (_isMultiThreaded == multiThreaded) return;
        
        lock (_lock)
        {
            // Wait for all active tasks to complete
            while (ActiveTaskCount > 0)
            {
                Thread.Sleep(10);
            }
            
            _isMultiThreaded = multiThreaded;
            
            if (_isMultiThreaded && _workers.Length == 0)
            {
                throw new InvalidOperationException("Cannot switch to multi-threaded mode after initialization. Create a new RenderTaskQueue instead.");
            }
        }
    }
    
    public void Dispose()
    {
        if (_disposed) return;
        
        _disposed = true;
        
        // Release semaphore to unblock workers
        for (int i = 0; i < _workers.Length; i++)
        {
            _semaphore.Release();
        }
        
        // Wait for workers to finish
        foreach (var worker in _workers)
        {
            worker?.Join(1000);
        }
        
        _semaphore.Dispose();
    }
    
    private record TaskWrapper(ITask Task, Action<ITask>? OnComplete);
}
