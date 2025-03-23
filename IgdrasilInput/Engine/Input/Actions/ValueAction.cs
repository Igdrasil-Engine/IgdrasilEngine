using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Actions;

public class ValueAction<T> : IAction<T>
{
    public event Action<IInputDevice?, T>? Performed;
    public event Action<IInputDevice?>? Completed;
    public IActionInteraction<T> Interaction { get; set; }

    public ValueAction(IActionInteraction<T> interaction, bool autoComplete = false)
    {
        Interaction = interaction;
        Performed += (_, obj) =>
        {
            lock (this)
            {
                Value = obj;
                IsPerforming = true;
            }
        };
        Completed += _ =>
        {
            lock (this)
            {
                Value = default;
                IsPerforming = false;
            }
        };
        InputSystem.Update += () =>
        {
            if (IsPerforming && autoComplete)
                Interaction.Complete(null, Completed);
        };
    }

    
    public void AddBinding(string mapping, IBinding<T> binding)
    {
        binding.Changed += (id, o) =>
        {
            if (!InputSystem.ActiveMappings.Contains(mapping)) return;
            Interaction.Perform(id, o, Performed);
        };
    }

    public bool IsPerforming { get; private set; }

    public T? Value { get; private set; }
    
}