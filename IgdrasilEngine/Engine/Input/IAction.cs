namespace IgdrasilEngine.Engine.Input;

public interface IAction
{
    public event Action<object?>? Performed;
    public event Action? Completed;
    public bool IsPerforming();
}