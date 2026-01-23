namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

public class SimpleTask<T> : ITask<T>
{
    private readonly Func<T> _task;
    private readonly Func<bool> _condition;
    private readonly Func<bool> _expires;
    private T? _result;

    public string Name { get; set; } = "SimpleTask<T>";
    public bool NeedWait { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Normal;
    public TaskCategory Category { get; set; } = TaskCategory.General;
    public CancellationToken? CancellationToken { get; set; }
    public T Result => _result!;

    public SimpleTask(Func<T> task, Func<bool> condition, Func<bool> expires, bool needWait)
    {
        _task = task;
        _condition = condition;
        _expires = expires;
        NeedWait = needWait;
    }

    public void Execute()
    {
        _result = _task.Invoke();
    }

    public bool CanExecute() => _condition.Invoke();
    public bool IsExpired() => _expires.Invoke();
    public void OnCancel() { }
}
