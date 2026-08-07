using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input;

public interface IAction
{
    public bool IsPerforming { get; }
    public object? Value { get; }
}
public interface IAction<out T> : IAction
{
    public event Action<IInputDevice?, T>? Performed;
    public event Action<IInputDevice?>? Completed;
    public new T? Value { get; }

    object? IAction.Value => Value;
}