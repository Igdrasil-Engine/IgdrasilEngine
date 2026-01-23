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

public static class TaskManager
{
    private static readonly ConcurrentDictionary<ITask, TaskExecutionInfo> _activeTasks = new();
    private static readonly Dictionary<TaskCategory, TaskQueue> _categoryQueues = new();
    private static RenderTaskQueue? _renderQueue;
    private static ILogger? _logger;
    
    public static TaskMetrics Metrics { get; } = new();
    public static event Action<IProgressReportingTask>? OnTaskProgressChanged;
    
    private static bool _initialized;
    private static bool _renderMultiThreaded;
    
    internal static void ChangeTaskProgress(IProgressReportingTask task) =>
        OnTaskProgressChanged?.Invoke(task);
    public static void Initialize(bool renderMultiThreaded = false, int renderThreadCount = 1)
    {
        if (_initialized) return;
        
        _logger = Igdrasil.GetLogger("TaskManager");
        _logger.Info("Task Manager initialization started...");
        Thread.CurrentThread.Name = "Render Thread";
        
        _renderMultiThreaded = renderMultiThreaded;
        
        // Initialize category queues
        _categoryQueues[TaskCategory.Loading] = new TaskQueue(4, "Loading");
        _categoryQueues[TaskCategory.Compute] = new TaskQueue(int.Max(1, Environment.ProcessorCount - 1), "Compute");
        _categoryQueues[TaskCategory.IO] = new TaskQueue(8, "IO");
        _categoryQueues[TaskCategory.Network] = new TaskQueue(2, "Network");
        _categoryQueues[TaskCategory.General] = new TaskQueue(Environment.ProcessorCount, "General");
        
        // Initialize render queue with specified mode
        _renderQueue = new RenderTaskQueue(renderMultiThreaded, renderThreadCount);
        
        _initialized = true;
        _logger.Info($"Task Manager initialized! Render mode: {(renderMultiThreaded ? "Multi-threaded" : "Single-threaded")}");
    }

    public static void AddTask(ITask task)
    {
        if (!_initialized) Initialize();
        
        var info = new TaskExecutionInfo(task, DateTime.Now);
        _activeTasks.TryAdd(task, info);
        
        _logger?.Debug($"Task added: {task.Name} ({task.GetType().Name}), Category: {task.Category}, Active: {_activeTasks.Count}");
        
        if (task.Category == TaskCategory.Render)
        {
            _renderQueue!.Enqueue(task, OnTaskComplete);
        }
        else
        {
            var queue = _categoryQueues[task.Category];
            queue.Enqueue(task, OnTaskComplete);
        }
    }
    
    public static TaskAwaiter<T> AddTask<T>(ITask<T> task)
    {
        if (!_initialized) Initialize();
        
        var awaiter = new TaskAwaiter<T>();
        var info = new TaskExecutionInfo(task, DateTime.Now);
        _activeTasks.TryAdd(task, info);
        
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
            _renderQueue!.Enqueue(task, completeCallback);
        }
        else
        {
            var queue = _categoryQueues[task.Category];
            queue.Enqueue(task, completeCallback);
        }
        
        return awaiter;
    }
    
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
        
        AddTask(task);
        return await tcs.Task;
    }
    
    private static void OnTaskComplete(ITask task)
    {
        var removed = _activeTasks.TryRemove(task, out var info);
        _logger?.Debug($"Task completed: {task.Name}, Removed: {removed}, Active: {_activeTasks.Count}");
        if (!removed) return;
        if (info == null) return;
        var duration = DateTime.Now - info.StartTime;
        Metrics.RecordExecution(task, duration, true);
    }

    public static void AddTask(Action task, Func<bool> condition, Func<bool> expires) => 
        AddTask(new SimpleTask(task, condition, expires, false));

    public static void AddTask(Action task, Func<bool> condition) => 
        AddTask(new SimpleTask(task, condition, () => false, false));

    public static void AddTask(Action task, bool needWait = false) => 
        AddTask(new SimpleTask(task, () => true, () => false, needWait));
    
    public static void AddTaskWithRetry(ITask task, RetryPolicy? retryPolicy = null)
    {
        AddTask(new RetryableTask(task, retryPolicy));
    }

    public static void AddRenderTask(ITask task)
    {
        if (!_initialized) Initialize();
        var renderTask = task;
        if (renderTask.Category != TaskCategory.Render)
        {
            // Force category to Render but preserve name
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

    public static void AddRenderTask(Action task) => 
        AddRenderTask(new SimpleTask(task, () => true, () => false, false) { Category = TaskCategory.Render });

    public static void CancelAllTasks(TaskCategory? category = null)
    {
        foreach (var kvp in _activeTasks)
        {
            if (category == null || kvp.Key.Category == category)
            {
                kvp.Key.CancellationToken?.Cancel();
                kvp.Key.OnCancel();
                Metrics.RecordCancellation(kvp.Key);
            }
        }
    }
    
    public static bool IsTaskActive(ITask task)
    {
        return _activeTasks.ContainsKey(task);
    }
    
    public static IEnumerable<TaskInfo> GetActiveTasks()
    {
        return _activeTasks.Select(kvp => new TaskInfo
        {
            Type = kvp.Key.GetType().Name,
            Priority = kvp.Key.Priority,
            Category = kvp.Key.Category,
            StartTime = kvp.Value.StartTime
        });
    }

    public static void WaitAll()
    {
        _logger?.Debug($"WaitAll started, active tasks: {_activeTasks.Count}");
        var pingTime = DateTime.Now;
        while (_activeTasks.Count > 0)
        {
            // Process render tasks in single-threaded mode to prevent deadlock
            if (!_renderMultiThreaded) RenderUpdate();
            
            Thread.Sleep(1);
            if (!((DateTime.Now - pingTime).TotalSeconds > 5)) continue;
            _logger?.Warning($"WaitAll timeout! Waiting for {_activeTasks.Count} tasks:");
            foreach (var kvp in _activeTasks) 
                _logger?.Warning($"  - {kvp.Key.Name} ({kvp.Key.GetType().Name}), Category: {kvp.Key.Category}, Time: {(DateTime.Now - kvp.Value.StartTime).TotalSeconds:F2}s");
            pingTime = DateTime.Now;
        }
        _logger?.Debug("WaitAll completed!");
    }

    public static void Wait()
    {
        while (_activeTasks.Any(kvp => kvp.Key.NeedWait))
            Thread.Sleep(1);
    }
    
    public static bool Wait(TimeSpan timeout)
    {
        var stopwatch = Stopwatch.StartNew();
        while (_activeTasks.Any(kvp => kvp.Key.NeedWait))
        {
            if (stopwatch.Elapsed >= timeout)
                return false;
            Thread.Sleep(1);
        }
        return true;
    }

    public static void RenderUpdate()
    {
        if (!_initialized) return;
        if (_renderMultiThreaded) return;
        try
        {
            _renderQueue!.ProcessSingleThreaded();
        }
        catch (Exception e)
        {
            throw new EngineTaskException(null, true, "Exception in Render Thread", e);
        }
        // In multi-threaded mode, render tasks are processed automatically by worker threads
    }
    
    public static void Shutdown()
    {
        CancelAllTasks();
        
        _renderQueue?.Dispose();
        _renderQueue = null;
        
        foreach (var queue in _categoryQueues.Values)
        {
            queue.Dispose();
        }
        
        _categoryQueues.Clear();
        _activeTasks.Clear();
        _initialized = false;
    }
    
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
        
        // Create new queue with new mode
        _renderMultiThreaded = multiThreaded;
        _renderQueue = new RenderTaskQueue(multiThreaded, threadCount);
        
        _logger?.Info("Render mode switched successfully");
    }

    private record TaskExecutionInfo(ITask Task, DateTime StartTime);

    private class EngineTaskException : IgdrasilException
    {
        private readonly ITask? _task;
        private readonly bool _inRenderThread;

        public EngineTaskException(ITask? task, bool inRenderThread)
        {
            _task = task;
            _inRenderThread = inRenderThread;
        }

        public EngineTaskException(ITask? task, bool inRenderThread, string? message) : base(message)
        {
            _task = task;
            _inRenderThread = inRenderThread;
        }

        public EngineTaskException(ITask? task, bool inRenderThread, string? message, Exception? innerException) : base(message, innerException)
        {
            _task = task;
            _inRenderThread = inRenderThread;
        }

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
                builder.AppendLine($"### Active Tasks: {_activeTasks.Count}");
                
                if (_renderQueue != null)
                {
                    builder.AppendLine($"### Render Queue Active: {_renderQueue.ActiveTaskCount}");
                }
                
                foreach (var category in _categoryQueues)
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
            builder.AppendLine($"#### Type: {_task.GetType().AssemblyQualifiedName}");
            builder.AppendLine($"#### Need Wait: {_task.NeedWait}");
            builder.AppendLine($"#### Priority: {_task.Priority}");
            builder.AppendLine($"#### Category: {_task.Category}");
        }

        public override string[] AdditionalTags => ["Task System"];
    }
}