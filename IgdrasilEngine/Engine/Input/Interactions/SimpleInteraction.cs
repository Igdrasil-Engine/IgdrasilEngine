using Microsoft.VisualBasic;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Interactions;

public class SimpleInteraction : IActionInteraction
{
    public void Perform(IInputDevice? device, object? o, Action<IInputDevice?, object?>? performed)
    {
        performed?.Invoke(device, o);
    }

    public void Complete(IInputDevice? device, Action<IInputDevice?>? completed)
    {
        completed?.Invoke(device);
    }
}