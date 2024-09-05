namespace IgdrasilEngine.Engine.Runtime;

public interface ITask
{
    public void Execute();
    public bool CanExecute();
    public bool IsExpired();
}