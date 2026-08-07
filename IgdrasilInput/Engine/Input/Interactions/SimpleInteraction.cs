using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Interactions;

public class SimpleInteraction<T> : IActionInteraction<T>
{
    public void Perform(IInputDevice? device, T o, Action<IInputDevice?, T>? performed)
    {
        performed?.Invoke(device, o);
    }

    public void Complete(IInputDevice? device, Action<IInputDevice?>? completed)
    {
        completed?.Invoke(device);
    }
}