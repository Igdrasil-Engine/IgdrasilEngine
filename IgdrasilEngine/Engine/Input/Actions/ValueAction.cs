using IgdrasilEngine.Editor.Attributes;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Actions;

public class ValueAction : IAction
{
    public event Action<IInputDevice, object?>? Performed;
    public event Action<IInputDevice?>? Completed;
    [SerializableField] public IActionInteraction Interaction { get; set; }
    private bool _performing;

    public ValueAction(IActionInteraction interaction)
    {
        Interaction = interaction;
        Performed += (_, obj) => _performing = obj is not null;
        Completed += _ => _performing = false;
        InputSystem.Update += () =>
        {
            if (_performing)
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

    public bool IsPerforming() => _performing;
    
}