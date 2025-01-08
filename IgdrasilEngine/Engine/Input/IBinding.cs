using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input;

public interface IBinding<out T>
{
    public event Action<IInputDevice?, T>? Changed;
}