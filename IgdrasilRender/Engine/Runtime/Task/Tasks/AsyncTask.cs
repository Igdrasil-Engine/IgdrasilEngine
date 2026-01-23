namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

public class AsyncTask : ITask
{
    private readonly Func<System.Threading.Tasks.Task> _asyncTask;
    private readonly Func<bool> _condition;
    private readonly Func<bool> _expires;
    private System.Threading.Tasks.Task? _runningTask;

    public string Name { get; set; } = "AsyncTask";
    public bool NeedWait { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Normal;
    public TaskCategory Category { get; set; } = TaskCategory.General;
    public CancellationToken? CancellationToken { get; set; }

    public AsyncTask(Func<System.Threading.Tasks.Task> asyncTask, bool needWait = false)
    {
        _asyncTask = asyncTask;
        _condition = () => true;
        _expires = () => false;
        NeedWait = needWait;
    }

    public void Execute()
    {
        _runningTask = _asyncTask();
        _runningTask.Wait();
    }

    public bool CanExecute() => _condition();
    public bool IsExpired() => _expires();
    public void OnCancel() { }
}
