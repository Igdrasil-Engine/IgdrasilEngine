using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input;

public interface IAction
{
    public event Action<IInputDevice, object?>? Performed;
    public event Action<IInputDevice?>? Completed;
    public bool IsPerforming { get; }
    public object? Value { get; }
    public T? Cast<T>() => Value is T t ? t : default;
}