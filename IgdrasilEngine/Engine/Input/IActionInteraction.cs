using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input;

public interface IActionInteraction<T>
{
    public void Perform(IInputDevice? device, T o, Action<IInputDevice?, T>? performed);
    public void Complete(IInputDevice? device, Action<IInputDevice?>? completed);
}