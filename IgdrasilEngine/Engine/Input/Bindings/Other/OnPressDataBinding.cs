using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Other;

public class OnPressDataBinding<T> : IBinding<T>
{
    private IBinding<bool>? _clickBinding;
    public IBinding<bool>? ClickBinding
    {
        get => _clickBinding;
        set
        {
            if (_clickBinding != null) _clickBinding.Changed -= Click;
            _clickBinding = value;
            if (_clickBinding != null) _clickBinding.Changed += Click;
        }
        
    }

    private void Click(IInputDevice? device, bool value)
    {
        _pressed = value;
        if (value) Changed?.Invoke(device, _value);
    }

    private IBinding<T>? _valueBinding;
    public IBinding<T>? ValueBinding
    {
        get => _valueBinding;
        set
        {
            if (_valueBinding != null) _valueBinding.Changed -= ChangeValue;
            _valueBinding = value;
            if (_valueBinding != null) _valueBinding.Changed += ChangeValue;
        }
    }

    private void ChangeValue(IInputDevice? device, T value)
    {
        _value = value;
        if (_pressed) Changed?.Invoke(device, _value);
    }

    private T _value = default!;
    private bool _pressed;
    
    public event Action<IInputDevice?, T>? Changed;
}