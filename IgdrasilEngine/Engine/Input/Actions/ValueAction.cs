using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Actions;

public class ValueAction : IAction
{
    public event Action<IInputDevice, object?>? Performed;
    public event Action<IInputDevice?>? Completed;
    [SerializableField] public IActionInteraction Interaction { get; set; }

    public ValueAction(IActionInteraction interaction)
    {
        Interaction = interaction;
        Performed += (_, obj) =>
        {
            Value = obj;
            IsPerforming = obj is not null;
        };
        Completed += _ =>
        {
            Value = null;
            IsPerforming = false;
        };
        InputSystem.Update += () =>
        {
            if (IsPerforming)
                Interaction.Complete(null, Completed);
        };
    }

    
    public void AddBinding(string mapping, IBinding binding)
    {
        binding.Changed += (id, o) =>
        {
            if (InputSystem.CurrentMapping != null && mapping != InputSystem.CurrentMapping) return;
            
            Interaction.Perform(id, o, Performed);
        };
    }

    public bool IsPerforming { get; private set; }

    public object? Value { get; private set; }
    
}