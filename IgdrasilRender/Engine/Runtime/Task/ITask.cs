namespace IgdrasilEngine.Engine.Runtime.Task;

public enum TaskPriority
{
    Critical = 0,
    High = 1,
    Normal = 2,
    Low = 3,
    Background = 4
}

public enum TaskCategory
{
    Loading,
    Compute,
    Render,
    IO,
    Network,
    General
}

public interface ITask
{
    string Name { get; set; }
    bool NeedWait { get; }
    TaskPriority Priority => TaskPriority.Normal;
    TaskCategory Category => TaskCategory.General;
    CancellationToken? CancellationToken => null;
    
    void Execute();
    bool CanExecute();
    bool IsExpired();
    void OnCancel() { }
}

public interface ITask<out T> : ITask
{
    T Result { get; }
}

public interface IProgressReportingTask : ITask
{
    float Progress { get; }
    string CurrentOperation { get; }
}

public interface IResettable
{
    void Reset();
}