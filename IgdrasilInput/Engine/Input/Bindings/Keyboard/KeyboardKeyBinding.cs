using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Keyboard;

public class KeyboardKeyBinding : IBinding<bool>
{
    public Key Key;
    public KeyboardKeyBinding(Key key)
    {
        Key = key;
        foreach (var keyboard in InputSystem.Keyboards)
        {
            keyboard.KeyUp += KeyUp;
            keyboard.KeyDown += KeyDown;
        }
    }
    
    private void KeyDown(IKeyboard keyboard, Key key, int scancode)
    {
        if (Key != key) return;
        Changed?.Invoke(keyboard, true);
    }
    private void KeyUp(IKeyboard keyboard, Key key, int scancode)
    {
        if (Key != key) return;
        Changed?.Invoke(keyboard, false);
    }
    
    public event Action<IInputDevice, bool>? Changed;
}