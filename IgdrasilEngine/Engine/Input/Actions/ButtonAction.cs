using IgdrasilEngine.Editor.Attributes;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Actions;

public class ButtonAction : IAction
{
    public event Action<IInputDevice, object?>? Performed;
    public event Action<IInputDevice>? Completed;
    [SerializableField] public IActionInteraction Interaction { get; set; }
    private bool _performing;

    public ButtonAction(IActionInteraction interaction)
    {
        Interaction = interaction;
        Performed += (_, obj) => _performing = obj is not null;
        Completed += _ => _performing = false;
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

    public bool IsPerforming() => _performing;
    
}