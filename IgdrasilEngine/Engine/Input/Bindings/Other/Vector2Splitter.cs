using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Other;

public class Vector2Splitter : IBinding<float>
{
    private IBinding<Vector2>? _vectorBinding;
    public SelectorType Type { get; set; }
    
    public IBinding<Vector2>? VectorBinding
    {
        get => _vectorBinding;
        set
        {
            if (_vectorBinding != null) _vectorBinding.Changed -= ChangeValue;
            _vectorBinding = value;
            if (_vectorBinding != null) _vectorBinding.Changed += ChangeValue;
        }
    }
    
    private void ChangeValue(IInputDevice? device, Vector2 value)
    {
        switch (Type)
        {
            case SelectorType.X:
                Changed?.Invoke(device, value.X);
                break;
            case SelectorType.Y:
                Changed?.Invoke(device, value.Y);
                break;
            case SelectorType.Length:
                Changed?.Invoke(device, value.Length);
                break;
            case SelectorType.LengthSquared:
                Changed?.Invoke(device, value.LengthSquared);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    public event Action<IInputDevice?, float>? Changed;

    public enum SelectorType
    {
        X,
        Y,
        Length,
        LengthSquared
    }
}