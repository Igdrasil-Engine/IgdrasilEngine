namespace IgdrasilEngine.Engine.Input;

public interface IActionInteraction
{
    public void Perform(object? o, Action<object>? performed);
    public void Complete(Action? completed);
}