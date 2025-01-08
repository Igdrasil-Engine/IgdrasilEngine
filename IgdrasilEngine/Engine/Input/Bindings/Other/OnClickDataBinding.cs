using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Other;

public class OnClickDataBinding<T> : IBinding<T>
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

    private void ChangeValue(IInputDevice? device, T value) => _value = value;
    private T _value = default!;
    
    public event Action<IInputDevice?, T>? Changed;
}