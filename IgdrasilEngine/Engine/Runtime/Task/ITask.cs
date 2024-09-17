namespace IgdrasilEngine.Engine.Runtime;

public interface ITask
{
    public bool NeedWait { get; protected set; }
    public void Execute();
    public bool CanExecute();
    public bool IsExpired();
}