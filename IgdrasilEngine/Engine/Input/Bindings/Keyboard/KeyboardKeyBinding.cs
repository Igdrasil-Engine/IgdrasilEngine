using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Keyboard;

public class KeyboardKeyBinding : IBinding
{
    [SerializableField] public Key Key;
    [SerializableField] public int Scancode;
    public KeyboardKeyBinding(Key key, int scancode)
    {
        Key = key;
        Scancode = scancode;
        foreach (var keyboard in InputSystem.Keyboards)
        {
            keyboard.KeyUp += KeyUp;
            keyboard.KeyDown += KeyDown;
        }
    }
    
    private void KeyDown(IKeyboard keyboard, Key key, int scancode)
    {
        if (Key != key || Scancode != scancode) return;
        Changed?.Invoke(keyboard, true);
    }
    private void KeyUp(IKeyboard keyboard, Key key, int scancode)
    {
        if (Key != key || Scancode != scancode) return;
        Changed?.Invoke(keyboard, null);
    }
    
    public event Action<IInputDevice, object?>? Changed;
}