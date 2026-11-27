using System.Diagnostics;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.Runtime.Task.Queues;
/// <summary>
/// Очередь задач рендеринга с поддержкой однопоточного и многопоточного режимов.
/// </summary>
internal class RenderTaskQueue : IDisposable
{
    /// <summary>
    /// Внутренняя очередь задач для однопоточного режима
    /// </summary>
    private readonly Queue<TaskWrapper> _queue = new();
    /// <summary>
    /// Список пропущенных задач для повторной постановки в очередь
    /// </summary>
    private readonly List<TaskWrapper> _skippedTasks = new();
    /// <summary>
    /// Приоритетная очередь задач для многопоточного режима
    /// </summary>
    private readonly PriorityQueue<TaskWrapper, TaskPriority> _priorityQueue = new();
    /// <summary>
    /// Семафор для управления рабочими потоками
    /// </summary>
    private readonly SemaphoreSlim _semaphore;
    /// <summary>
    /// Рабочие потоки для выполнения задач
    /// </summary>
    private readonly Thread[] _workers;
    /// <summary>
    /// Блокировка для синхронизации доступа к очередям
    /// </summary>
    private readonly object _lock = new();
    /// <summary>
    /// Флаг, указывающий, что очередь была освобождена
    /// </summary>
    private volatile bool _disposed;
    /// <summary>
    /// Флаг многопоточности
    /// </summary>
    private volatile bool _isMultiThreaded;
    /// <summary>
    /// Логгер для сообщений очереди задач
    /// </summary>
    private ILogger? _logger;

    /// <summary>
    /// Количество активных задач в очереди
    /// </summary>
    public int ActiveTaskCount { get; private set; }
    /// <summary>
    /// Является ли очередь многопоточной
    /// </summary>
    public bool IsMultiThreaded => _isMultiThreaded;
    
    /// <summary>
    /// Создает очередь задач рендеринга
    /// </summary>
    /// <param name="loggerFactory">Функция получения логгера по имени.</param>
    /// <param name="multiThreaded">Флаг, указывающий, будет ли очередь работать в многопоточном режиме</param>
    /// <param name="maxThreads">Максимальное количество потоков для многопоточного режима</param>
    public RenderTaskQueue(Func<string, ILogger>? loggerFactory, bool multiThreaded, int maxThreads = 1)
    {
        _logger = loggerFactory?.Invoke("TaskQueue-Render");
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
    
    /// <summary>
    /// Ставит задачу в очередь на выполнение
    /// </summary>
    /// <param name="task">Задача для выполнения</param>
    /// <param name="onComplete">Действие, вызываемое после завершения задачи</param>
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
    
    /// <summary>
    /// Обрабатывает задачи в однопоточном режиме
    /// </summary>
    /// <exception cref="InvalidOperationException">Вызывается, если очередь настроена на многопоточный режим</exception>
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
                if (wrapper.Task.IsExpired() || wrapper.Task.CancellationToken?.IsCancelled == true)
                {
                    try { wrapper.Task.OnCancel(); }
                    finally { wrapper.OnComplete?.Invoke(wrapper.Task); }
                    continue;
                }
                if (wrapper.Task.CanExecute())
                {
                    TaskManager.SetTaskWaiting(wrapper.Task, false);
                    ExecuteTaskOnCurrentThread(wrapper);
                }
                else
                {
                    TaskManager.SetTaskWaiting(wrapper.Task, true);
                    _skippedTasks.Add(wrapper);
                }
            }
            
            // Re-enqueue skipped tasks
            foreach (var wrapper in _skippedTasks) _queue.Enqueue(wrapper);
            _skippedTasks.Clear();
        }
    }
    
    /// <summary>
    /// Рабочий цикл для многопоточного режима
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
                _logger?.Error($"RenderTaskQueue worker error: {ex.Message}");
            }
        }
    }
    
    /// <summary>
    /// Выполняет задачу в текущем потоке
    /// </summary>
    /// <param name="wrapper">Обертка задачи для выполнения</param>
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

        }
        catch (TaskCancelledException)
        {
            // Task was cancelled, just ignore
            wrapper.Task.OnCancel();
        }
        catch (Exception ex)
        {
            _logger?.Error($"Render task execution error: {ex.Message}");
            throw;
        }
        finally { wrapper.OnComplete?.Invoke(wrapper.Task); }
    }
    
    /// <summary>
    /// Выполняет задачу в рабочем потоке
    /// </summary>
    /// <param name="wrapper">Обертка задачи для выполнения</param>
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
                if (!task.IsExpired()) { TaskManager.SetTaskWaiting(task, true); Enqueue(task, wrapper.OnComplete); }
                else wrapper.Task.OnCancel();
                return;
            }
            
            // Execute
            TaskManager.SetTaskWaiting(task, false);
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
            _logger?.Error($"Render task execution error: {ex.Message}");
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
    /// Переключает режим очереди между однопоточным и многопоточным
    /// </summary>
    /// <param name="multiThreaded">Флаг, указывающий, использовать ли многопоточный режим</param>
    /// <exception cref="InvalidOperationException">Если попытаться переключиться в многопоточный режим после инициализации</exception>
    public void SwitchMode(bool multiThreaded)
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
    
    /// <summary>
    /// Освобождает ресурсы очереди задач
    /// </summary>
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
    
    /// <summary>
    /// Вспомогательная структура для обертки задачи с колбэком
    /// </summary>
    private record TaskWrapper(ITask Task, Action<ITask>? OnComplete);
}
