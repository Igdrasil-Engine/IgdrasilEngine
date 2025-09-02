namespace IgdrasilEngine.Engine.Runtime.Task;

public interface ITask
{
    public bool NeedWait { get; }
    public void Execute();
    public bool CanExecute();
    public bool IsExpired();
}