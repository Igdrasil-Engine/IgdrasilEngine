using IgdrasilEngine.Engine.Exceptions;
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
        if (_disposed) return;
        
        lock (_lock) _queue.Enqueue(new TaskWrapper(task, onComplete), task.Priority);
        _semaphore.Release();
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
                else wrapper.Task.OnCancel();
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
            _logger?.Error($"Task execution failed: {ex.Message}");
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
    
    /// <summary>
    /// Освобождает ресурсы очереди задач.
    /// </summary>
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
    
    /// <summary>
    /// Обертка задачи с колбэком по завершении.
    /// </summary>
    /// <param name="Task">Задача для выполнения.</param>
    /// <param name="OnComplete">Действие, вызываемое после завершения задачи.</param>
    private record TaskWrapper(ITask Task, Action<ITask>? OnComplete);
}
