using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Keyboard;

public class KeyboardAxisBinding : IBinding
{
    [SerializableField] public Key PositiveKey;
    [SerializableField] public Key NegativeKey;
    [SerializableField] public int Scancode;
    public KeyboardAxisBinding(Key key, int scancode)
    {
        PositiveKey = key;
        NegativeKey = key;
        Scancode = scancode;
        foreach (var keyboard in InputSystem.Keyboards)
        {
            keyboard.KeyUp += KeyUp;
            keyboard.KeyDown += KeyDown;
        }
    }
    
    private void KeyDown(IKeyboard keyboard, Key key, int scancode)
    {
        if (PositiveKey == key && Scancode == scancode) Changed?.Invoke(keyboard, 1);
        if (NegativeKey == key && Scancode == scancode) Changed?.Invoke(keyboard, -1);
    }
    private void KeyUp(IKeyboard keyboard, Key key, int scancode)
    {
        if ((PositiveKey != key && NegativeKey != key) || Scancode != scancode) return;
        Changed?.Invoke(keyboard, null);
    }
    
    public event Action<IInputDevice, object?>? Changed;
}