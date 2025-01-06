using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Actions;

public class ButtonAction : IAction
{
    public event Action<IInputDevice, object?>? Performed;
    public event Action<IInputDevice?>? Completed;
    [SerializableField] public IActionInteraction Interaction { get; set; }

    public ButtonAction(IActionInteraction interaction)
    {
        Interaction = interaction;
        Performed += (_, obj) =>
        {
            Value = true;
            IsPerforming = obj is not null;
        };
        Completed += _ =>
        {
            Value = false;
            IsPerforming = false;
        };
    }

    
    public void AddBinding(string mapping, IBinding binding)
    {
        binding.Changed += (index, o) =>
        {
            if (InputSystem.CurrentMapping != null && mapping != InputSystem.CurrentMapping) return;
            if (o != null) 
                Interaction.Perform(index, o, Performed);
            else 
                Interaction.Complete(index, Completed);
        };
    }

    public bool IsPerforming { get; private set; }

    public object? Value { get; private set; }
    
}