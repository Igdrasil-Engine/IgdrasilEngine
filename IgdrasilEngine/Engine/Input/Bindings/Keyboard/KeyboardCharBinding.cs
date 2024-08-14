using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Keyboard;

public class KeyboardCharBinding : IBinding
{
    public KeyboardCharBinding()
    {
        foreach (var keyboard in InputSystem.Keyboards)
        {
            keyboard.KeyChar += KeyChar;
        }
    }

    private void KeyChar(IKeyboard keyboard, char c)
    {
        Changed?.Invoke(c);
    }
    
    public event Action<object?>? Changed;
}