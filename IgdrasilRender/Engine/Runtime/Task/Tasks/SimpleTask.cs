namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

public class SimpleTask : ITask
{
    private readonly Action _task;
    private readonly Func<bool> _condition;
    private readonly Func<bool> _expires;

    public string Name { get; set; } = "SimpleTask";
    public bool NeedWait { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Normal;
    public TaskCategory Category { get; set; } = TaskCategory.General;
    public CancellationToken? CancellationToken { get; set; }

    public SimpleTask(Action task, Func<bool> condition, Func<bool> expires, bool needWait)
    {
        _task = task;
        _condition = condition;
        _expires = expires;
        NeedWait = needWait;
    }

    public void Execute()
    {
        _task.Invoke();
    }

    public bool CanExecute()
    {
        return _condition.Invoke();
    }

    public bool IsExpired()
    {
        return _expires.Invoke();
    }

    public void OnCancel() { }

    protected bool Equals(SimpleTask other)
    {
        return _task.Equals(other._task) && _condition.Equals(other._condition) && _expires.Equals(other._expires);
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        return obj.GetType() == GetType() && Equals((SimpleTask)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_task, _condition, _expires);
    }
}