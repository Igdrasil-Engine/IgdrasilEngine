namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

public class DependentTask : ITask
{
    private readonly ITask _innerTask;
    private readonly List<ITask> _dependencies;

    public string Name 
    { 
        get => _innerTask.Name; 
        set => _innerTask.Name = value; 
    }
    public bool NeedWait => _innerTask.NeedWait;
    public TaskPriority Priority => _innerTask.Priority;
    public TaskCategory Category => _innerTask.Category;
    public CancellationToken? CancellationToken => _innerTask.CancellationToken;

    public DependentTask(ITask innerTask, params ITask[] dependencies)
    {
        _innerTask = innerTask;
        _dependencies = new List<ITask>(dependencies);
    }

    public DependentTask DependsOn(ITask task)
    {
        _dependencies.Add(task);
        return this;
    }

    public void Execute() => _innerTask.Execute();

    public bool CanExecute()
    {
        // Check if all dependencies are completed
        if (!AreDependenciesMet())
            return false;

        return _innerTask.CanExecute();
    }

    public bool IsExpired() => _innerTask.IsExpired();
    public void OnCancel() => _innerTask.OnCancel();

    private bool AreDependenciesMet()
    {
        return _dependencies.All(d => !TaskManager.IsTaskActive(d));
    }
}
