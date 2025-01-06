using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Keyboard;

public class KeyboardCharBinding : IBinding<char>
{
    public KeyboardCharBinding()
    {
        foreach (var keyboard in InputSystem.Keyboards)
            keyboard.KeyChar += KeyChar;
    }

    private void KeyChar(IKeyboard keyboard, char c)
    {
        Changed?.Invoke(keyboard, c);
    }
    
    public event Action<IInputDevice, char>? Changed;
}