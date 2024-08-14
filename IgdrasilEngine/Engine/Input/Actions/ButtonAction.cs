using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEngine.Engine.Input.Actions;

public class ButtonAction : IAction
{
    public event Action<object?>? Performed;
    public event Action? Completed;
    [SerializableField] public IActionInteraction Interaction { get; set; }
    private bool _performing;

    public ButtonAction(IActionInteraction interaction)
    {
        Interaction = interaction;
        Performed += obj => _performing = obj is true;
        Completed += () => _performing = false;
    }

    
    public void AddBinding(string mapping, IBinding binding)
    {
        binding.Changed += o =>
        {
            if (InputSystem.CurrentMapping != null && mapping != InputSystem.CurrentMapping) return;
            if (o != null) 
                Interaction.Perform(o, Performed);
            else 
                Interaction.Complete(Completed);
        };
    }

    public bool IsPerforming() => _performing;
    
}