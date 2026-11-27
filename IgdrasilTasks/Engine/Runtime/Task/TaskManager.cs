using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Runtime.Task.Awaiters;
using IgdrasilEngine.Engine.Runtime.Task.Metrics;
using IgdrasilEngine.Engine.Runtime.Task.Queues;
using IgdrasilEngine.Engine.Runtime.Task.Tasks;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.Runtime.Task;

/// <summary>
/// Менеджер задач для управления асинхронными задачами в движке
/// </summary>
public static class TaskManager
{
    private static Func<string, ILogger>? _loggerFactory;

    /// <summary>
    /// Активные задачи в системе
    /// </summary>
    private static readonly ConcurrentDictionary<ITask, TaskExecutionInfo> ActiveTasks = new();
    /// <summary>
    /// Очереди задач по категориям
    /// </summary>
    private static readonly Dictionary<TaskCategory, TaskQueue> CategoryQueues = [];
    /// <summary>
    /// Очередь рендер задач
    /// </summary>
    private static RenderTaskQueue? _renderQueue;
    /// <summary>
    /// Логгер менеджера задач
    /// </summary>
    private static ILogger? _logger;
    
    /// <summary>
    /// Метрики выполнения задач
    /// </summary>
    // ReSharper disable once MemberCanBePrivate.Global
    public static TaskMetrics Metrics { get; } = new();
    /// <summary>
    /// Событие изменения прогресса задачи
    /// </summary>
    public static event Action<IProgressReportingTask>? OnTaskProgressChanged;
    
    /// <summary>
    /// Инициализирован ли менеджер задач
    /// </summary>
    private static bool _initialized;

    /// <summary>Whether a running host currently owns the task queues.</summary>
    public static bool IsInitialized => _initialized;
    /// <summary>
    /// Рендерится ли в многопоточном режиме
    /// </summary>
    private static bool _renderMultiThreaded;
    
    /// <summary>
    /// Вызывает событие изменения прогресса задачи
    /// </summary>
    /// <param name="task">Задача, прогресс которой изменился</param>
    internal static void ChangeTaskProgress(IProgressReportingTask task) =>
        OnTaskProgressChanged?.Invoke(task);
    /// <summary>
    /// Инициализирует менеджер задач
    /// </summary>
    /// <param name="loggerFactory">Функция получения логгера по имени.</param>
    /// <param name="renderMultiThreaded">Флаг, указывающий, использовать ли многопоточный режим рендеринга</param>
    /// <param name="renderThreadCount">Количество потоков для рендеринга в многопоточном режиме</param>
    // ReSharper disable once MemberCanBePrivate.Global
    public static void Initialize(Func<string, ILogger>? loggerFactory, bool renderMultiThreaded = false, int renderThreadCount = 1)
    {
        if (_initialized) return;
        _loggerFactory = loggerFactory;
        _logger = loggerFactory?.Invoke("TaskManager");
        _logger?.Info("Task Manager initialization started...");
        Thread.CurrentThread.Name = "Render Thread";
        
        _renderMultiThreaded = renderMultiThreaded;
        
        // Initialize category queues
        CategoryQueues[TaskCategory.Loading] = new TaskQueue(loggerFactory, 4, "Loading");
        CategoryQueues[TaskCategory.Compute] = new TaskQueue(loggerFactory, int.Max(1, Environment.ProcessorCount - 1), "Compute");
        CategoryQueues[TaskCategory.IO] = new TaskQueue(loggerFactory, 8, "IO");
        CategoryQueues[TaskCategory.Network] = new TaskQueue(loggerFactory, 2, "Network");
        CategoryQueues[TaskCategory.General] = new TaskQueue(loggerFactory, Environment.ProcessorCount, "General");
        
        // Initialize the render queue with a specified mode
        _renderQueue = new RenderTaskQueue(loggerFactory, renderMultiThreaded, renderThreadCount);
        
        _initialized = true;
        _logger?.Info($"Task Manager initialized! Render mode: {(renderMultiThreaded ? "Multi-threaded" : "Single-threaded")}");
    }

    /// <summary>
    /// Добавляет задачу в менеджер задач
    /// </summary>
    /// <param name="task">Задача для добавления</param>
    public static void AddTask(ITask task)
    {
        if (!_initialized) Initialize(null);
        
        var info = new TaskExecutionInfo(task, DateTime.Now);
        ActiveTasks.TryAdd(task, info);
        
        _logger?.Debug($"Task added: {task.Name} ({task.GetType().Name}), Category: {task.Category}, Active: {ActiveTasks.Count}");
        
        if (task.Category == TaskCategory.Render)
        {
            // ReSharper disable once NullableWarningSuppressionIsUsed
            _renderQueue!.Enqueue(task, OnTaskComplete);
        }
        else
        {
            var queue = CategoryQueues[task.Category];
            queue.Enqueue(task, OnTaskComplete);
        }
    }
    
    /// <summary>
    /// Добавляет задачу в менеджер задач и возвращает ожидатель результата
    /// </summary>
    /// <typeparam name="T">Тип результата задачи</typeparam>
    /// <param name="task">Задача для добавления</param>
    /// <returns>Ожидатель результата задачи</returns>
    // ReSharper disable once MemberCanBePrivate.Global
    public static TaskAwaiter<T> AddTask<T>(ITask<T> task)
    {
        if (!_initialized) Initialize(null);
        
        var awaiter = new TaskAwaiter<T>();
        var info = new TaskExecutionInfo(task, DateTime.Now);
        ActiveTasks.TryAdd(task, info);
        
        Action<ITask> completeCallback = completedTask =>
        {
            try
            {
                awaiter.SetResult(task.Result);
            }
            catch (Exception ex)
            {
                awaiter.SetException(ex);
            }
            finally
            {
                OnTaskComplete(completedTask);
            }
        };
        
        if (task.Category == TaskCategory.Render)
        {
            // ReSharper disable once NullableWarningSuppressionIsUsed
            _renderQueue!.Enqueue(task, completeCallback);
        }
        else
        {
            var queue = CategoryQueues[task.Category];
            queue.Enqueue(task, completeCallback);
        }
        
        return awaiter;
    }
    
    /// <summary>
    /// Добавляет асинхронную задачу и возвращает ожидатель её завершения
    /// </summary>
    /// <param name="action">Действие для выполнения</param>
    /// <param name="category">Категория задачи</param>
    /// <param name="priority">Приоритет задачи</param>
    /// <returns>Ожидатель завершения задачи</returns>
    public static TaskAwaiter AddTaskAsync(Action action, TaskCategory category = TaskCategory.General, TaskPriority priority = TaskPriority.Normal)
    {
        var awaiter = new TaskAwaiter();
        var task = new SimpleTask(
            () =>
            {
                try
                {
                    action();
                    awaiter.SetComplete();
                }
                catch (Exception ex)
                {
                    awaiter.SetException(ex);
                }
            },
            () => true,
            () => false,
            false
        )
        {
            Category = category,
            Priority = priority
        };
        
        AddTask(task);
        return awaiter;
    }
    
    /// <summary>
    /// Добавляет асинхронную задачу с результатом и возвращает ожидатель результата
    /// </summary>
    /// <typeparam name="T">Тип результата задачи</typeparam>
    /// <param name="work">Функция, выполняющая задачу</param>
    /// <param name="category">Категория задачи</param>
    /// <param name="priority">Приоритет задачи</param>
    /// <returns>Ожидатель результата задачи</returns>
    public static async Task<T> RunAsync<T>(Func<T> work, TaskCategory category = TaskCategory.General, TaskPriority priority = TaskPriority.Normal)
    {
        var tcs = new TaskCompletionSource<T>();
        
        var task = new SimpleTask<T>(
            () =>
            {
                try
                {
                    var result = work();
                    tcs.SetResult(result);
                    return result;
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                    throw;
                }
            },
            () => true,
            () => false,
            false
        )
        {
            Category = category,
            Priority = priority
        };
        
#pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
        AddTask(task);
#pragma warning restore CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
        return await tcs.Task;
    }
    
    /// <summary>
    /// Обрабатывает завершение задачи
    /// </summary>
    /// <param name="task">Завершённая задача</param>
    private static void OnTaskComplete(ITask task)
    {
        var removed = ActiveTasks.TryRemove(task, out var info);
        _logger?.Debug($"Task completed: {task.Name}, Removed: {removed}, Active: {ActiveTasks.Count}");
        if (!removed) return;
        if (info == null) return;
        var duration = DateTime.Now - info.StartTime;
        Metrics.RecordExecution(task, duration, true);
    }

    /// <summary>
    /// Добавляет простую задачу в менеджер задач
    /// </summary>
    /// <param name="task">Действие для выполнения</param>
    /// <param name="condition">Условие выполнения задачи</param>
    /// <param name="expires">Условие истечения срока задачи</param>
    public static void AddTask(Action task, Func<bool> condition, Func<bool> expires) => 
        AddTask(new SimpleTask(task, condition, expires, false));

    /// <summary>
    /// Добавляет простую задачу в менеджер задач
    /// </summary>
    /// <param name="task">Действие для выполнения</param>
    /// <param name="condition">Условие выполнения задачи</param>
    public static void AddTask(Action task, Func<bool> condition) => 
        AddTask(new SimpleTask(task, condition, () => false, false));

    /// <summary>
    /// Добавляет простую задачу в менеджер задач
    /// </summary>
    /// <param name="task">Действие для выполнения</param>
    /// <param name="needWait">Флаг, указывающий, нужно ли ждать завершения задачи</param>
    public static void AddTask(Action task, bool needWait = false) => 
        AddTask(new SimpleTask(task, () => true, () => false, needWait));

    /// <summary>
    /// Добавляет задачу с политикой повторных попыток в менеджер задач
    /// </summary>
    /// <param name="task">Задача для выполнения</param>
    /// <param name="retryPolicy">Политика повторных попыток</param>
    public static void AddTaskWithRetry(ITask task, RetryPolicy? retryPolicy = null) => 
        AddTask(new RetryableTask(task, retryPolicy));

    /// <summary>
    /// Добавляет рендер задачу в менеджер задач
    /// </summary>
    /// <param name="task">Задача для выполнения</param>
    // ReSharper disable once MemberCanBePrivate.Global
    public static void AddRenderTask(ITask task)
    {
        if (!_initialized) Initialize(null);
        var renderTask = task;
        if (renderTask.Category != TaskCategory.Render)
        {
            // Force category to Render but preserve the name
            renderTask = new SimpleTask(task.Execute, task.CanExecute, task.IsExpired, task.NeedWait)
            {
                Name = task.Name,
                Category = TaskCategory.Render,
                Priority = task.Priority,
                CancellationToken = task.CancellationToken
            };
        }
        AddTask(renderTask);
    }

    /// <summary>
    /// Добавляет рендер задачу в менеджер задач
    /// </summary>
    /// <param name="task">Действие для выполнения</param>
    public static void AddRenderTask(Action task) => 
        AddRenderTask(new SimpleTask(task, () => true, () => false, false) { Category = TaskCategory.Render });

    /// <summary>
    /// Отменяет все активные задачи или задачи определённой категории
    /// </summary>
    /// <param name="category">Категория задач для отмены. Если null, отменяются все задачи.</param>
    // ReSharper disable once MemberCanBePrivate.Global
    public static void CancelAllTasks(TaskCategory? category = null)
    {
        foreach (var kvp in ActiveTasks)
        {
            if (category == null || kvp.Key.Category == category)
            {
                kvp.Key.CancellationToken?.Cancel();
                kvp.Key.OnCancel();
                Metrics.RecordCancellation(kvp.Key);
            }
        }
    }

    /// <summary>
    /// Проверяет, активна ли задача
    /// </summary>
    /// <param name="task">Задача для проверки</param>
    /// <returns>True, если задача активна, иначе false</returns>
    public static bool IsTaskActive(ITask task) => 
        ActiveTasks.ContainsKey(task);

    /// <summary>
    /// Получает список всех активных задач
    /// </summary>
    /// <returns>Список информации об активных задачах</returns>
    public static IEnumerable<TaskInfo> GetActiveTasks() => 
        ActiveTasks.Select(kvp => new TaskInfo
        {
            Type = kvp.Key.GetType().Name,
            Priority = kvp.Key.Priority,
            Category = kvp.Key.Category,
            StartTime = kvp.Value.StartTime
        });

    /// <summary>
    /// Ожидает завершения готовых и выполняющихся задач; задачи в ожидании условий или срока не удерживают барьер
    /// </summary>
    public static void WaitAll()
    {
        RefreshWaitingTasks();
        _logger?.Debug($"WaitAll started, active tasks: {ActiveTasks.Count}");
        var pingTime = DateTime.Now;
        while (HasRunnableTasks(requireWait: false))
        {
            // Process render tasks in single-threaded mode to prevent deadlock
            if (!_renderMultiThreaded) RenderUpdate();
            
            Thread.Sleep(1);
            if (!((DateTime.Now - pingTime).TotalSeconds > 5)) continue;
            _logger?.Warning($"WaitAll timeout! Waiting for {ActiveTasks.Count} tasks:");
            foreach (var kvp in ActiveTasks) 
                _logger?.Warning($"  - {kvp.Key.Name} ({kvp.Key.GetType().Name}), Category: {kvp.Key.Category}, Time: {(DateTime.Now - kvp.Value.StartTime).TotalSeconds:F2}s");
            pingTime = DateTime.Now;
        }
        _logger?.Debug("WaitAll completed!");
    }

    /// <summary>
    /// Ожидает завершения готовых и выполняющихся задач с NeedWait; не ждёт наступления условий
    /// </summary>
    public static void Wait()
    {
        RefreshWaitingTasks();
        while (HasRunnableTasks(requireWait: true))
        {
            if (!_renderMultiThreaded) RenderUpdate();
            Thread.Sleep(1);
        }
    }
    
    /// <summary>
    /// Ожидает готовые и выполняющиеся задачи с NeedWait и тайм-аутом; не ждёт наступления условий
    /// </summary>
    /// <param name="timeout">Максимальное время ожидания</param>
    /// <returns>True, если готовая и выполняющаяся работа завершилась до тайм-аута; ожидание условий не учитывается</returns>
    public static bool Wait(TimeSpan timeout)
    {
        RefreshWaitingTasks();
        var stopwatch = Stopwatch.StartNew();
        while (HasRunnableTasks(requireWait: true))
        {
            if (!_renderMultiThreaded) RenderUpdate();
            if (!HasRunnableTasks(requireWait: true)) return true;
            if (stopwatch.Elapsed >= timeout)
                return false;
            Thread.Sleep(1);
        }
        return true;
    }

    /// <summary>
    /// Обновляет рендер задачи в однопоточном режиме
    /// </summary>
    /// <exception cref="EngineTaskException">Если возникает исключение при обновлении рендера</exception>
    // ReSharper disable once MemberCanBePrivate.Global
    public static void RenderUpdate()
    {
        if (!_initialized) return;
        if (_renderMultiThreaded) return;
        try
        {
            _renderQueue?.ProcessSingleThreaded();
        }
        catch (Exception e)
        {
            throw new EngineTaskException(null, true, "Exception in Render Thread", e);
        }
        // In multithreaded mode, render tasks are processed automatically by worker threads
    }
    
    /// <summary>
    /// Завершает работу менеджера задач и освобождает ресурсы
    /// </summary>
    public static void Shutdown()
    {
        CancelAllTasks();
        
        _renderQueue?.Dispose();
        _renderQueue = null;
        
        foreach (var queue in CategoryQueues.Values)
        {
            queue.Dispose();
        }
        
        CategoryQueues.Clear();
        ActiveTasks.Clear();
        _initialized = false;
    }
    
    /// <summary>
    /// Устанавливает режим рендеринга (однопоточный или многопоточный)
    /// </summary>
    /// <param name="multiThreaded">Если true, устанавливается многопоточный режим рендеринга</param>
    /// <param name="threadCount">Количество потоков для многопоточного режима</param>
    /// <exception cref="InvalidOperationException">Если TaskManager не инициализирован перед изменением режима рендеринга</exception>
    public static void SetRenderMode(bool multiThreaded, int threadCount = 1)
    {
        if (!_initialized)
        {
            throw new InvalidOperationException("TaskManager must be initialized before changing render mode");
        }
        
        if (_renderMultiThreaded == multiThreaded) return;
        
        _logger?.Info($"Switching render mode to {(multiThreaded ? "multi-threaded" : "single-threaded")}");
        
        // Dispose old queue
        _renderQueue?.Dispose();
        
        // Create a new queue with a new mode
        _renderMultiThreaded = multiThreaded;
        _renderQueue = new RenderTaskQueue(_loggerFactory, multiThreaded, threadCount);
        
        _logger?.Info("Render mode switched successfully");
    }

    /// <summary>
    /// Информация о выполнении задачи
    /// </summary>
    /// <param name="Task">Задача</param>
    /// <param name="StartTime">Время начала выполнения</param>
    // ReSharper disable once NotAccessedPositionalProperty.Local
    private static void RefreshWaitingTasks()
    {
        foreach (var queue in CategoryQueues.Values) queue.RefreshConditions();
        if (!_renderMultiThreaded) RenderUpdate();
    }

    // Scheduling state is published by the queues, so waiting never calls user predicates on another thread.
    internal static void SetTaskWaiting(ITask task, bool waiting)
    {
        if (ActiveTasks.TryGetValue(task, out var info)) Volatile.Write(ref info.Waiting, waiting ? 1 : 0);
    }

    private static bool HasRunnableTasks(bool requireWait) => ActiveTasks.Any(pair =>
        (!requireWait || pair.Key.NeedWait) && Volatile.Read(ref pair.Value.Waiting) == 0);

    private record TaskExecutionInfo(ITask Task, DateTime StartTime) { public int Waiting; }

    /// <summary>
    /// Исключение, связанное с выполнением задачи в движке
    /// </summary>
    private class EngineTaskException : IgdrasilException
    {
        /// <summary>
        /// Задача, вызвавшая исключение
        /// </summary>
        private readonly ITask? _task;
        /// <summary>
        /// Происходит ли исключение в рендер потоке
        /// </summary>
        private readonly bool _inRenderThread;

        /// <summary>
        /// Создает исключение, связанное с выполнением задачи
        /// </summary>
        /// <param name="task">Задача, вызвавшая исключение</param>
        /// <param name="inRenderThread">Происходит ли исключение в рендер потоке</param>
        // ReSharper disable once UnusedMember.Local
        public EngineTaskException(ITask? task, bool inRenderThread)
        {
            _task = task;
            _inRenderThread = inRenderThread;
        }

        /// <summary>
        /// Создает исключение, связанное с выполнением задачи
        /// </summary>
        /// <param name="task">Задача, вызвавшая исключение</param>
        /// <param name="inRenderThread">Происходит ли исключение в рендер потоке</param>
        /// <param name="message">Сообщение исключения</param>
        // ReSharper disable once UnusedMember.Local
        public EngineTaskException(ITask? task, bool inRenderThread, string? message) : base(message)
        {
            _task = task;
            _inRenderThread = inRenderThread;
        }

        /// <summary>
        /// Создает исключение, связанное с выполнением задачи
        /// </summary>
        /// <param name="task">Задача, вызвавшая исключение</param>
        /// <param name="inRenderThread">Происходит ли исключение в рендер потоке</param>
        /// <param name="message">Сообщение исключения</param>
        /// <param name="innerException">Внутреннее исключение</param>
        public EngineTaskException(ITask? task, bool inRenderThread, string? message, Exception? innerException) : base(message, innerException)
        {
            _task = task;
            _inRenderThread = inRenderThread;
        }
        
        /// <summary>
        /// Записывает дополнительные данные об исключении
        /// </summary>
        /// <param name="builder">Строковый строитель для записи данных</param>
        public override void WriteAdditionalData(StringBuilder builder)
        {
            if (_inRenderThread)
            {
                builder.AppendLine("## Exception In Render Thread:");
                builder.AppendLine($"### Render Queue Mode: {(_renderMultiThreaded ? "Multi-threaded" : "Single-threaded")}");
                if (_renderQueue != null)
                {
                    builder.AppendLine($"### Render Queue Active: {_renderQueue.ActiveTaskCount}");
                }
            }
            else
            {
                builder.AppendLine("## Exception In Worker Thread:");
                builder.AppendLine($"### Active Tasks: {ActiveTasks.Count}");
                
                if (_renderQueue != null)
                {
                    builder.AppendLine($"### Render Queue Active: {_renderQueue.ActiveTaskCount}");
                }
                
                foreach (var category in CategoryQueues)
                {
                    builder.AppendLine($"### {category.Key} Queue Active: {category.Value.ActiveTaskCount}");
                }
            }
            
            builder.AppendLine("## Metrics:");
            builder.AppendLine($"### Total Executed: {Metrics.TotalExecuted}");
            builder.AppendLine($"### Total Failed: {Metrics.TotalFailed}");
            builder.AppendLine($"### Total Cancelled: {Metrics.TotalCancelled}");
            builder.AppendLine($"### Average Execution Time: {Metrics.AverageExecutionTime.TotalMilliseconds:F2}ms");

            if (_task == null) return;
            builder.AppendLine("### Task:");
            builder.AppendLine($"#### Type: {_task.Name} ({_task.GetType().AssemblyQualifiedName})");
            builder.AppendLine($"#### Need Wait: {_task.NeedWait}");
            builder.AppendLine($"#### Priority: {_task.Priority}");
            builder.AppendLine($"#### Category: {_task.Category}");
        }

        /// <summary>
        /// Дополнительные теги для исключения
        /// </summary>
        public override string[] AdditionalTags => ["Task System"];
    }
}
