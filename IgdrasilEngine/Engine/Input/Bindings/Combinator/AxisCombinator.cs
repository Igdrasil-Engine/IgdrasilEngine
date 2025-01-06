using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Combinator;

public class AxisCombinator : IBinding<float>
{
    private bool _positiveState;
    private bool _negativeState;
    
    private IBinding<bool>? _positiveBinding;
    
    public IBinding<bool>? PositiveBinding
    {
        get => _positiveBinding;
        set
        {
            if (_positiveBinding != null) _positiveBinding.Changed -= SetPositive;
            _positiveBinding = value;
            if (_positiveBinding != null) _positiveBinding.Changed += SetPositive;
        }
    }

    private IBinding<bool>? _negativeBinding;
    public IBinding<bool>? NegativeBinding
    {
        get => _negativeBinding;
        set
        {
            if (_negativeBinding != null) _negativeBinding.Changed -= SetNegative;
            _negativeBinding = value;
            if (_negativeBinding != null) _negativeBinding.Changed += SetNegative;
        }
    }


    private void SetPositive(IInputDevice device, bool state)
    {
        _positiveState = state;
        SendChange(device);
    }
    private void SetNegative(IInputDevice device, bool state)
    {
        _negativeState = state;
        SendChange(device);
    }

    private void SendChange(IInputDevice device)
    {
        switch (_positiveState)
        {
            case true when !_negativeState:
                Changed?.Invoke(device, 1);
                break;
            case false when _negativeState:
                Changed?.Invoke(device, -1);
                break;
            default:
                Changed?.Invoke(device, 0);
                break;
        }
    }


    public AxisCombinator(IBinding<bool>? positiveBinding, IBinding<bool>? negativeBinding)
    {
        PositiveBinding = positiveBinding;
        NegativeBinding = negativeBinding;
    }
    
    
    public event Action<IInputDevice, float>? Changed;
}