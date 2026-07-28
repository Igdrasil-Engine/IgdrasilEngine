# Task Manager Usage Examples

## Initialization

```csharp
// For OpenGL (single-threaded rendering)
TaskManager.Initialize(renderMultiThreaded: false);

// For Vulkan/DirectX (multi-threaded rendering)
TaskManager.Initialize(renderMultiThreaded: true, renderThreadCount: 4);
```

## Basic Task Execution

```csharp
// Simple task
TaskManager.AddTask(() => Console.WriteLine("Hello"));

// Task with priority
var task = new SimpleTask(() => LoadData(), () => true, () => false, false)
{
    Priority = TaskPriority.High,
    Category = TaskCategory.Loading
};
TaskManager.AddTask(task);

// Async/await integration
var result = await TaskManager.RunAsync(() => ComputeValue(), TaskCategory.Compute);
```

## Task Groups

```csharp
// Load multiple assets in parallel
using var group = new TaskGroup();
group.Add(new TextureLoadingTask("tex1.png"))
     .Add(new TextureLoadingTask("tex2.png"))
     .Add(new ModelLoadingTask("model.obj"))
     .Execute();

await group.WaitAllAsync();
Console.WriteLine($"Loaded {group.CompletedTasks} assets");
```

## Progress Reporting

```csharp
public class FileLoadingTask : ProgressTask<byte[]>
{
    private readonly string _filePath;
    
    public FileLoadingTask(string filePath)
    {
        _filePath = filePath;
        Category = TaskCategory.IO;
    }
    
    public override void Execute()
    {
        SetOperation("Reading file...");
        SetProgress(0.0f);
        
        var fileSize = new FileInfo(_filePath).Length;
        using var stream = File.OpenRead(_filePath);
        var buffer = new byte[fileSize];
        
        int totalRead = 0;
        int bytesRead;
        while ((bytesRead = stream.Read(buffer, totalRead, (int)(fileSize - totalRead))) > 0)
        {
            totalRead += bytesRead;
            SetProgress((float)totalRead / fileSize);
        }
        
        SetOperation("Complete");
        SetProgress(1.0f);
        SetResult(buffer);
    }
}

// Usage
var task = new FileLoadingTask("large_file.dat");
task.ProgressChanged += progress => Console.WriteLine($"Loading: {progress * 100:F0}%");
var awaiter = TaskManager.AddTask(task);
var data = await awaiter;
```

## Retry Policy

```csharp
// Network request with retry
var networkTask = new NetworkRequestTask("https://api.example.com/data");
TaskManager.AddTaskWithRetry(networkTask, RetryPolicy.NetworkRetry);

// Custom retry policy
var customRetry = new RetryPolicy
{
    MaxRetries = 5,
    ShouldRetry = ex => ex is IOException,
    BackoffStrategy = attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt))
};
TaskManager.AddTaskWithRetry(task, customRetry);
```

## Cancellation

```csharp
var cancellationToken = new CancellationToken();

var task = new SimpleTask(() =>
{
    for (int i = 0; i < 100; i++)
    {
        cancellationToken.ThrowIfCancelled();
        Thread.Sleep(10);
    }
}, () => true, () => false, false)
{
    CancellationToken = cancellationToken
};

TaskManager.AddTask(task);

// Later...
cancellationToken.Cancel();

// Or cancel all tasks of a category
TaskManager.CancelAllTasks(TaskCategory.Loading);
```

## Task Dependencies

```csharp
// Task A must complete before Task B
var taskA = new DataLoadingTask();
var taskB = new DependentTask(new DataProcessingTask(), taskA);

TaskManager.AddTask(taskA);
TaskManager.AddTask(taskB); // Will wait for taskA automatically
```

## Async/Await with Results

```csharp
// Execute with awaitable result
var result = await TaskManager.RunAsync(() =>
{
    Thread.Sleep(1000);
    return 42;
}, TaskCategory.Compute, TaskPriority.High);

Console.WriteLine($"Result: {result}");
```

## Metrics and Monitoring

```csharp
// Get active tasks
var activeTasks = TaskManager.GetActiveTasks();
foreach (var task in activeTasks)
{
    if (task.IsStuck)
    {
        Console.WriteLine($"Stuck task: {task.Type} running for {task.Duration}");
    }
}

// View metrics
var metrics = TaskManager.Metrics;
Console.WriteLine($"Total executed: {metrics.TotalExecuted}");
Console.WriteLine($"Average time: {metrics.AverageExecutionTime}");
Console.WriteLine($"Failed: {metrics.TotalFailed}");

// Per-category stats
foreach (var (category, stats) in metrics.CategoryStats)
{
    Console.WriteLine($"{category}: {stats.Executed} tasks, avg {stats.AverageExecutionTime}");
}
```

## Render Thread Tasks

```csharp
// Execute on render thread (for OpenGL/Vulkan calls)
TaskManager.AddRenderTask(() =>
{
    // This runs on the main render thread
    texture.Upload();
    shader.Compile();
});

// In your main loop
while (running)
{
    TaskManager.RenderUpdate(); // Process render thread tasks
    Render();
}
```

## Wait Operations

```csharp
// Wait for all tasks
TaskManager.WaitAll();

// Wait for critical tasks only
TaskManager.Wait();

// Wait with timeout
bool completed = TaskManager.Wait(TimeSpan.FromSeconds(5));
if (!completed)
{
    Console.WriteLine("Timeout waiting for tasks");
}
```

## Render Tasks

```csharp
// Single-threaded mode (OpenGL)
TaskManager.Initialize(renderMultiThreaded: false);

// In render loop
while (isRunning)
{
    TaskManager.RenderUpdate(); // Process render tasks on current thread
    
    // Your rendering code
    RenderScene();
    SwapBuffers();
}

// Multi-threaded mode (Vulkan)
TaskManager.Initialize(renderMultiThreaded: true, renderThreadCount: 4);

// Render tasks are processed automatically
TaskManager.AddRenderTask(() => RecordCommandBuffer());
// No need to call RenderUpdate() in multi-threaded mode

// Switch modes at runtime
TaskManager.SetRenderMode(multiThreaded: true, threadCount: 4);
```

## Shutdown

```csharp
// At application exit
TaskManager.Shutdown(); // Cancels all tasks and cleans up queues
```
