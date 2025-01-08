using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Actions;

public class ButtonAction : IAction<bool>
{
    private bool _value;
    public event Action<IInputDevice?, bool>? Performed;
    public event Action<IInputDevice?>? Completed;
    public IActionInteraction<bool> Interaction { get; set; }

    public ButtonAction(IActionInteraction<bool> interaction)
    {
        Interaction = interaction;
        Performed += (_, obj) =>
        {
            lock (this)
            {
                Value = true;
                IsPerforming = obj;
            }
        };
        Completed += _ =>
        {
            lock (this)
            {
                Value = false;
                IsPerforming = false;
            }
        };
    }

    
    public void AddBinding(string mapping, IBinding<bool> binding)
    {
        binding.Changed += (index, o) =>
        {
            if (!InputSystem.ActiveMappings.Contains(mapping)) return;
            if (o) Interaction.Perform(index, o, Performed);
            else Interaction.Complete(index, Completed);
        };
    }

    public bool IsPerforming { get; private set; }

    public bool Value { get; private set; }
    
}