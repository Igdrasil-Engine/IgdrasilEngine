using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input;

public interface IAction
{
    public event Action<IInputDevice, object?>? Performed;
    public event Action<IInputDevice?>? Completed;
    public bool IsPerforming();
}