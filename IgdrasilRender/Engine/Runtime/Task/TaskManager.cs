using System.Text;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Runtime.Task.Tasks;

namespace IgdrasilEngine.Engine.Runtime.Task;

public static class TaskManager
{
    private static readonly HashSet<ITask> TaskList = [];
    private static readonly Queue<ITask> RenderWaitlist = [];
    private static readonly List<ITask> RenderTasks = [];
    
    
    public static void Initialize()
    {
        Igdrasil.Logger.Info("Task Manager initialization started...");
        Thread.CurrentThread.Name = "Render Thread";
        Igdrasil.Logger.Info("Task Manager initialized!");
    }

    public static void AddTask(ITask task)
    {
        lock (TaskList) TaskList.Add(task);
        ThreadPool.QueueUserWorkItem(RunTask, task);
    }

    private static void RunTask(object? state)
    {
        if (state is not ITask task || task.IsExpired()) return;
        if (!task.CanExecute())
        {
            AddTask(task);
            return;
        }
        try
        {
            task.Execute();
            lock (TaskList) TaskList.Remove(task);
        }
        catch (Exception e)
        {
            throw new EngineTaskException(task, false, "Exception in Thread Pool", e);
        }
    }
    
    public static void AddTask(Action task, Func<bool> condition, Func<bool> expires) => 
        AddTask(new SimpleTask(task, condition, expires, false));

    public static void AddTask(Action task, Func<bool> condition) => 
        AddTask(new SimpleTask(task, condition, () => false, false));

    public static void AddTask(Action task, bool needWait = false) => 
        AddTask(new SimpleTask(task, () => true, () => false, needWait));

    public static void AddRenderTask(ITask task)
    {
        lock (RenderWaitlist) RenderWaitlist.Enqueue(task);
    }

    public static void AddRenderTask(Action task) => 
        AddRenderTask(new SimpleTask(task, () => true, () => false, false));

    public static void WaitAll()
    {
        bool condition;
        lock (TaskList) condition = TaskList.Count > 0;
        while (condition)
        {
            Thread.Sleep(1);
            lock (TaskList) condition = TaskList.Count > 0;
        }
    }

    public static void Wait()
    {
        bool condition;
        lock (TaskList) condition = TaskList.Any(task => task.NeedWait);
        while (condition)
        {
            Thread.Sleep(1);
            lock (TaskList) condition = TaskList.Any(task => task.NeedWait);
        }
    }

    public static void RenderUpdate()
    {
        lock (RenderWaitlist)
        {
            while (RenderWaitlist.TryDequeue(out var task))
            {
                if (task == null)
                    throw new EngineTaskException(null, true, "No task to render");
                if (task.IsExpired()) continue;
                if (task.CanExecute())
                {
                    try
                    {
                        task.Execute();
                    }
                    catch (Exception e)
                    {
                        throw new EngineTaskException(task, true, "Exception in Render Thread", e);
                    }
                }
                else RenderTasks.Add(task);
            }

            RenderTasks.ForEach(task => RenderWaitlist.Enqueue(task));
            RenderTasks.Clear();
        }
    }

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
                builder.AppendLine("## Exception In Thread Pool:");
                builder.AppendLine($"### Thread Count: {ThreadPool.ThreadCount}");
                builder.AppendLine($"### Queued Tasks: {ThreadPool.PendingWorkItemCount}");
                builder.AppendLine($"### Completed Tasks: {ThreadPool.CompletedWorkItemCount}");
            }
            else
            {
                lock (RenderWaitlist)
                {
                    builder.AppendLine("## Exception Render Thread:");
                    builder.AppendLine($"### Waitlist Count: {RenderWaitlist.Count}");
                    builder.AppendLine($"### Skipped Count: {RenderTasks.Count}");
                }
            }

            if (_task == null) return;
            builder.AppendLine("### Task:");
            builder.AppendLine($"#### Type: {_task.GetType().AssemblyQualifiedName}");
            builder.AppendLine($"#### Need Wait: {_task.NeedWait}");
        }

        public override string[] AdditionalTags => ["Task System"];
    }
}