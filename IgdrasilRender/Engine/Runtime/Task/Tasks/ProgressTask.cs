using IgdrasilEngine.Engine.Math;

namespace IgdrasilEngine.Engine.Runtime.Task.Tasks;

public abstract class ProgressTask : IProgressReportingTask
{
    private float _progress;
    private string _currentOperation = "";

    public string Name { get; set; } = "ProgressTask";
    public bool NeedWait { get; protected set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Normal;
    public TaskCategory Category { get; set; } = TaskCategory.General;
    public CancellationToken? CancellationToken { get; set; }

    public float Progress => _progress;
    public string CurrentOperation => _currentOperation;

    public event Action<float>? ProgressChanged;
    public event Action<string>? OperationChanged;

    protected void SetProgress(float progress)
    {
        _progress = progress.Clamp(0f, 1f);
        ProgressChanged?.Invoke(_progress);
        TaskManager.ChangeTaskProgress(this);
    }

    protected void SetOperation(string operation)
    {
        _currentOperation = operation;
        OperationChanged?.Invoke(_currentOperation);
    }

    public abstract void Execute();
    public virtual bool CanExecute() => true;
    public virtual bool IsExpired() => false;
    public virtual void OnCancel() { }
}

public abstract class ProgressTask<T> : IProgressReportingTask, ITask<T>
{
    private float _progress;
    private string _currentOperation = "";
    private T? _result;

    public string Name { get; set; } = "ProgressTask<T>";
    public bool NeedWait { get; protected set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Normal;
    public TaskCategory Category { get; set; } = TaskCategory.General;
    public CancellationToken? CancellationToken { get; set; }

    public float Progress => _progress;
    public string CurrentOperation => _currentOperation;
    public T Result => _result!;

    public event Action<float>? ProgressChanged;
    public event Action<string>? OperationChanged;

    protected void SetProgress(float progress)
    {
        _progress = progress.Clamp(0f, 1f);
        ProgressChanged?.Invoke(_progress);
        TaskManager.ChangeTaskProgress(this);
    }

    protected void SetOperation(string operation)
    {
        _currentOperation = operation;
        OperationChanged?.Invoke(_currentOperation);
    }

    protected void SetResult(T result)
    {
        _result = result;
    }

    public abstract void Execute();
    public virtual bool CanExecute() => true;
    public virtual bool IsExpired() => false;
    public virtual void OnCancel() { }
}
