namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

public class DelayedTask : ITask
{
    private readonly Action _task;
    private readonly DateTime _time;
    private readonly Func<bool> _expires;

    public DelayedTask(Action task, DateTime time, Func<bool> expires, bool needWait)
    {
        _task = task;
        _time = time;
        _expires = expires;
        NeedWait = needWait;
    }

    public string Name { get; set; } = "DelayedTask";
    public bool NeedWait { get; set; }

    public void Execute()
    {
        _task.Invoke();
    }

    public bool CanExecute()
    {
        return DateTime.Now > _time;
    }

    public bool IsExpired()
    {
        return _expires.Invoke();
    }

    protected bool Equals(DelayedTask other)
    {
        return _task.Equals(other._task) && _time.Equals(other._time) && _expires.Equals(other._expires);
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((ExpirableTask)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_task, _time, _expires);
    }
}