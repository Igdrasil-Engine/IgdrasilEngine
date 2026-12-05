using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Runtime.Task.Tasks;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.Runtime.Task.Queues;

/// <summary>
/// Очередь задач с приоритетами и пулом рабочих потоков.
/// </summary>
internal class TaskQueue : IDisposable
{
    /// <summary>
    /// Очередь задач с приоритетами.
    /// </summary>
    private readonly PriorityQueue<TaskWrapper, TaskPriority> _queue = new();
    private readonly PriorityQueue<TaskWrapper, DateTime> _waiting = new();
    private readonly Timer _timer;
    /// <summary>
    /// Семафор для управления рабочими потоками.
    /// </summary>
    private readonly SemaphoreSlim _semaphore;
    /// <summary>
    /// Рабочие потоки очереди задач.
    /// </summary>
    private readonly Thread[] _workers;
    /// <summary>
    /// Блокировка для потокобезопасного доступа к очереди.
    /// </summary>
    private readonly object _lock = new();
    /// <summary>
    /// Логгер для очереди задач.
    /// </summary>
    private readonly ILogger? _logger;
    /// <summary>
    /// Флаг, указывающий на то, что очередь была освобождена.
    /// </summary>
    private volatile bool _disposed;
    
    /// <summary>
    /// Количество активных задач в очереди.
    /// </summary>
    public int ActiveTaskCount { get; private set; }

    /// <summary>
    /// Создает очередь задач с указанным количеством рабочих потоков.
    /// </summary>
    /// <param name="loggerFactory">Функция получения логгера по имени.</param>
    /// <param name="maxThreads">Максимальное количество рабочих потоков.</param>
    /// <param name="threadPrefix">Префикс имени для рабочих потоков.</param>
    public TaskQueue(Func<string, ILogger>? loggerFactory, int maxThreads, string threadPrefix)
    {
        _logger = loggerFactory?.Invoke($"TaskQueue-{threadPrefix}");
        _semaphore = new SemaphoreSlim(0);
        _timer = new Timer(ReleaseDueTasks, null, Timeout.Infinite, Timeout.Infinite);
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
    
    /// <summary>
    /// Добавляет задачу в очередь на выполнение.
    /// </summary>
    /// <param name="task">Задача для выполнения.</param>
    /// <param name="onComplete">Действие, вызываемое после завершения задачи.</param>
    public void Enqueue(ITask task, Action<ITask>? onComplete = null)
    {
        var wrapper = new TaskWrapper(task, onComplete);
        if (!Schedule(wrapper, task is DelayedTask delayed ? delayed.Time : DateTime.Now)) CancelPending(wrapper);
    }
    
    private bool Schedule(TaskWrapper wrapper, DateTime due)
    {
        lock (_lock)
        {
            if (_disposed) return false;
            if (due > DateTime.Now)
            {
                TaskManager.SetTaskWaiting(wrapper.Task, true);
                _waiting.Enqueue(wrapper, due);
                ArmTimer();
            }
            else
            {
                TaskManager.SetTaskWaiting(wrapper.Task, false);
                _queue.Enqueue(wrapper, wrapper.Task.Priority);
                _semaphore.Release();
            }
            return true;
        }
    }

    // A barrier requests one fresh worker-side evaluation of parked conditions, never a busy polling loop.
    public void RefreshConditions()
    {
        lock (_lock)
        {
            if (_disposed || _waiting.Count == 0) return;
            List<(TaskWrapper Wrapper, DateTime Due)> future = [];
            var now = DateTime.Now;
            while (_waiting.TryDequeue(out var wrapper, out var due))
            {
                if (wrapper.Task is DelayedTask && due > now && wrapper.Task.CancellationToken?.IsCancelled != true)
                    future.Add((wrapper, due));
                else
                {
                    TaskManager.SetTaskWaiting(wrapper.Task, false);
                    _queue.Enqueue(wrapper, wrapper.Task.Priority);
                    _semaphore.Release();
                }
            }
            foreach (var item in future) _waiting.Enqueue(item.Wrapper, item.Due);
            ArmTimer();
        }
    }

    private void ArmTimer()
    {
        if (!_waiting.TryPeek(out _, out var due)) { _timer.Change(Timeout.Infinite, Timeout.Infinite); return; }
        var milliseconds = Math.Clamp((due - DateTime.Now).TotalMilliseconds, 1, uint.MaxValue - 1.0);
        _timer.Change(TimeSpan.FromMilliseconds(milliseconds), Timeout.InfiniteTimeSpan);
    }

    private void ReleaseDueTasks(object? state)
    {
        lock (_lock)
        {
            if (_disposed) return;
            var now = DateTime.Now;
            while (_waiting.TryPeek(out _, out var due) && due <= now)
            {
                var wrapper = _waiting.Dequeue();
                TaskManager.SetTaskWaiting(wrapper.Task, false);
                _queue.Enqueue(wrapper, wrapper.Task.Priority);
                _semaphore.Release();
            }
            ArmTimer();
        }
    }

    private void CancelPending(TaskWrapper wrapper)
    {
        try { wrapper.Task.OnCancel(); }
        catch (Exception ex) { _logger?.Error($"Task cancellation failed: {ex.Message}"); }
        finally { wrapper.OnComplete?.Invoke(wrapper.Task); }
    }

    /// <summary>
    /// Основной цикл рабочего потока для выполнения задач из очереди.
    /// </summary>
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
                _logger?.Error($"TaskQueue worker error: {ex.Message}");
            }
        }
    }
    
    /// <summary>
    /// Выполняет задачу из очереди.
    /// </summary>
    /// <param name="wrapper">Обертка задачи для выполнения.</param>
    private void ExecuteTask(TaskWrapper wrapper)
    {
        var terminal = true;
        try
        {
            var task = wrapper.Task;
            
            // Check cancellation
            task.CancellationToken?.ThrowIfCancelled();
            
            if (task.IsExpired()) { task.OnCancel(); return; }
            if (!task.CanExecute())
            {
                // Arbitrary conditions have no notification API. Retry at a bounded rate instead of spinning.
                var due = task is DelayedTask delayed && delayed.Time > DateTime.Now
                    ? delayed.Time : DateTime.Now.AddMilliseconds(10);
                if (Schedule(wrapper, due)) terminal = false;
                else task.OnCancel();
                return;
            }
            
            // Execute
            task.Execute();

        }
        catch (TaskCancelledException)
        {
            wrapper.Task.OnCancel();
        }
        catch (Exception ex)
        {
            _logger?.Error($"Task execution failed: {ex.Message}");
            throw;
        }
        finally
        {
            try { if (terminal) wrapper.OnComplete?.Invoke(wrapper.Task); }
            finally { lock (_lock) ActiveTaskCount--; }
        }
    }
    
    /// <summary>
    /// Освобождает ресурсы очереди задач.
    /// </summary>
    public void Dispose()
    {
        List<TaskWrapper> pending = [];
        lock (_lock)
        {
            if (_disposed) return;
            _disposed = true;
            _timer.Change(Timeout.Infinite, Timeout.Infinite);
            while (_queue.TryDequeue(out var ready, out _)) pending.Add(ready);
            while (_waiting.TryDequeue(out var waiting, out _)) pending.Add(waiting);
        }
        _timer.Dispose();
        foreach (var wrapper in pending) CancelPending(wrapper);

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
    
    /// <summary>
    /// Обертка задачи с колбэком по завершении.
    /// </summary>
    /// <param name="Task">Задача для выполнения.</param>
    /// <param name="OnComplete">Действие, вызываемое после завершения задачи.</param>
    private record TaskWrapper(ITask Task, Action<ITask>? OnComplete);
}
