using IgdrasilEngine.Editor.Attributes;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Gamepad;

public class GamepadTriggerBinding : IBinding
{
    [SerializableField] public int TriggerIndex;
    public GamepadTriggerBinding(int triggerIndex)
    {
        TriggerIndex = triggerIndex;
        foreach (var gamepad in InputSystem.Gamepads)
            gamepad.TriggerMoved += OnTriggerMoved;
        
    }

    private void OnTriggerMoved(IGamepad gamepad, Trigger trigger)
    {
        if (trigger.Index != TriggerIndex) return;
        Changed?.Invoke(trigger.Position);
    }

    public event Action<object?>? Changed;
}