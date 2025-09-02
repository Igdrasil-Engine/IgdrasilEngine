namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

public class SimpleTask(Action task, Func<bool> condition, Func<bool> expires, bool needWait)
    : ITask
{
    private readonly Action _task = task;
    private readonly Func<bool> _condition = condition;
    private readonly Func<bool> _expires = expires;

    public bool NeedWait { get; set; } = needWait;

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