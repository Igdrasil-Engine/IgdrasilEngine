namespace IgdrasilEngine.Engine.Runtime.Tasks;

public class SimpleTask : ITask
{
    private readonly Action _task;
    private readonly Func<bool> _condition;

    public SimpleTask(Action task, Func<bool> condition)
    {
        _task = task;
        _condition = condition;
    }

    public void Execute()
    {
        _task.Invoke();
    }

    public bool CanExecute()
    {
        return _condition.Invoke();
    }
}