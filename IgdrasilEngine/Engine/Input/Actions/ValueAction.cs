using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEngine.Engine.Input.Actions;

public class ValueAction : IAction
{
    public event Action<object?>? Performed;
    public event Action? Completed;
    [SerializableField] public IActionInteraction Interaction { get; set; }
    private bool _performing;

    public ValueAction(IActionInteraction interaction)
    {
        Interaction = interaction;
        Performed += obj => _performing = obj is not null;
        Completed += () => _performing = false;
        InputSystem.Update += () =>
        {
            if (_performing)
                Interaction.Complete(Completed);
        };
    }

    
    public void AddBinding(string mapping, IBinding binding)
    {
        binding.Changed += o =>
        {
            if (InputSystem.CurrentMapping != null && mapping != InputSystem.CurrentMapping) return;
            
            Interaction.Perform(o, Performed);
        };
    }

    public bool IsPerforming() => _performing;
    
}