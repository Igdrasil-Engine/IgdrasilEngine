namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

public class ExpirableTask : ITask
{
    private readonly Action _task;
    private readonly Func<bool> _condition;
    private readonly DateTime _time;

    public ExpirableTask(Action task, Func<bool> condition, DateTime time, bool needWait)
    {
        _task = task;
        _condition = condition;
        _time = time;
        NeedWait = needWait;
    }

    public string Name { get; set; } = "ExpirableTask";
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
        return DateTime.Now > _time;
    }

    protected bool Equals(ExpirableTask other)
    {
        return _task.Equals(other._task) && _condition.Equals(other._condition) && _time.Equals(other._time);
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
        return HashCode.Combine(_task, _condition, _time);
    }
}