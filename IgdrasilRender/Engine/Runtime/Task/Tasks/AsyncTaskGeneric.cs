namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

public class AsyncTask<T> : ITask<T>
{
    private readonly Func<System.Threading.Tasks.Task<T>> _asyncTask;
    private readonly Func<bool> _condition;
    private readonly Func<bool> _expires;
    private T? _result;

    public string Name { get; set; } = "AsyncTask<T>";
    public bool NeedWait { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Normal;
    public TaskCategory Category { get; set; } = TaskCategory.General;
    public CancellationToken? CancellationToken { get; set; }
    public T Result => _result!;

    public AsyncTask(Func<System.Threading.Tasks.Task<T>> asyncTask, bool needWait = false)
    {
        _asyncTask = asyncTask;
        _condition = () => true;
        _expires = () => false;
        NeedWait = needWait;
    }

    public void Execute()
    {
        var task = _asyncTask();
        task.Wait();
        _result = task.Result;
    }

    public bool CanExecute() => _condition();
    public bool IsExpired() => _expires();
    public void OnCancel() { }
}
