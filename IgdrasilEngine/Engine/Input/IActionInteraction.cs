using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input;

public interface IActionInteraction
{
    public void Perform(IInputDevice? device, object? o, Action<IInputDevice, object?>? performed);
    public void Complete(IInputDevice? device, Action<IInputDevice?>? completed);
}