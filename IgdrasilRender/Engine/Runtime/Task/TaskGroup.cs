using IgdrasilEngine.Engine.Runtime.Task.Tasks;

namespace IgdrasilEngine.Engine.Runtime.Task;

public class TaskGroup : IDisposable
{
    private readonly List<ITask> _tasks = new();
    private CountdownEvent? _countdown;
    private readonly object _lock = new();
    private bool _isExecuting;
    
    public int TotalTasks => _tasks.Count;
    public int CompletedTasks { get; private set; }
    public bool IsCompleted => CompletedTasks >= TotalTasks;
    
    public TaskGroup Add(ITask task)
    {
        if (_isExecuting)
            throw new InvalidOperationException("Cannot add tasks to a group that is already executing");
        
        lock (_lock)
        {
            _tasks.Add(task);
        }
        return this;
    }
    
    public TaskGroup Add(Action action, TaskPriority priority = TaskPriority.Normal)
    {
        return Add(new SimpleTask(action, () => true, () => false, false)
        {
            Priority = priority
        });
    }
    
    public void Execute()
    {
        if (_isExecuting)
            throw new InvalidOperationException("Task group is already executing");
        
        _isExecuting = true;
        _countdown = new CountdownEvent(_tasks.Count);
        CompletedTasks = 0;
        
        foreach (var task in _tasks)
        {
            TaskManager.AddTask(new WrappedTask(task, OnTaskComplete));
        }
    }
    
    private void OnTaskComplete(ITask task)
    {
        lock (_lock)
        {
            CompletedTasks++;
        }
        _countdown?.Signal();
    }
    
    public void WaitAll()
    {
        if (!_isExecuting)
            throw new InvalidOperationException("Task group has not been executed yet");
        
        _countdown?.Wait();
    }
    
    public bool WaitAll(TimeSpan timeout)
    {
        if (!_isExecuting)
            throw new InvalidOperationException("Task group has not been executed yet");
        
        return _countdown?.Wait(timeout) ?? false;
    }
    
    public async System.Threading.Tasks.Task WaitAllAsync()
    {
        if (!_isExecuting)
            throw new InvalidOperationException("Task group has not been executed yet");
        
        await System.Threading.Tasks.Task.Run(() => _countdown?.Wait());
    }
    
    public void Dispose()
    {
        _countdown?.Dispose();
    }
    
    private class WrappedTask : ITask
    {
        private readonly ITask _innerTask;
        private readonly Action<ITask> _onComplete;
        
        public WrappedTask(ITask innerTask, Action<ITask> onComplete)
        {
            _innerTask = innerTask;
            _onComplete = onComplete;
        }

        public string Name
        {
            get => _innerTask.Name;
            set => _innerTask.Name = value;
        }
        public bool NeedWait => _innerTask.NeedWait;
        public TaskPriority Priority => _innerTask.Priority;
        public TaskCategory Category => _innerTask.Category;
        public CancellationToken? CancellationToken => _innerTask.CancellationToken;
        
        public void Execute()
        {
            try
            {
                _innerTask.Execute();
            }
            finally
            {
                _onComplete(_innerTask);
            }
        }
        
        public bool CanExecute() => _innerTask.CanExecute();
        public bool IsExpired() => _innerTask.IsExpired();
        public void OnCancel() => _innerTask.OnCancel();
    }
}
