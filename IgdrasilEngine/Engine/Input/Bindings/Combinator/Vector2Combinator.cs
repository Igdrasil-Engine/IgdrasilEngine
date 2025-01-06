using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Combinator;

public class Vector2Combinator : IBinding<Vector2>
{  
    private float _xState;
    private float _yState;
    
    private IBinding<float>? _xBinding;
    public IBinding<float>? XBinding
    {
        get => _xBinding;
        set
        {
            if (_xBinding != null) _xBinding.Changed -= SetX;
            _xBinding = value;
            if (_xBinding != null) _xBinding.Changed += SetX;
        }
    }

    private IBinding<float>? _yBinding;
    public IBinding<float>? YBinding
    {
        get => _yBinding;
        set
        {
            if (_yBinding != null) _yBinding.Changed -= SetY;
            _yBinding = value;
            if (_yBinding != null) _yBinding.Changed += SetY;
        }
    }

    public bool Normalize { get; private set; }

    private void SetX(IInputDevice device, float state)
    {
        _xState = state;
        Changed?.Invoke(device, Normalize 
            ? new Vector2(_xState, _yState).Normalized 
            : new Vector2(_xState, _yState));
    }
    private void SetY(IInputDevice device, float state)
    {
        _yState = state;
        Changed?.Invoke(device, Normalize 
            ? new Vector2(_xState, _yState).Normalized 
            : new Vector2(_xState, _yState));
    }


    public Vector2Combinator(IBinding<float>? xBinding, IBinding<float>? yBinding, bool normalize = false)
    {
        XBinding = xBinding;
        YBinding = yBinding;
        Normalize = normalize;
    }
    
    
    public event Action<IInputDevice, Vector2>? Changed;
}