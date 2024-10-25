namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

public class SimpleTask : ITask
{
    private readonly Action _task;
    private readonly Func<bool> _condition;
    private readonly Func<bool> _expires;

    public SimpleTask(Action task, Func<bool> condition, Func<bool> expires, bool needWait)
    {
        _task = task;
        _condition = condition;
        _expires = expires;
        NeedWait = needWait;
    }

    public bool NeedWait { get; set; }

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
        if (obj.GetType() != this.GetType()) return false;
        return Equals((SimpleTask)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_task, _condition, _expires);
    }
}