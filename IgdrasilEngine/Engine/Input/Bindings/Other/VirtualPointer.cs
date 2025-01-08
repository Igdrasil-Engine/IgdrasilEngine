using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Other;

public class VirtualPointer : ECS.System, IBinding<Vector2>
{
    private  IBinding<Vector2>? _directionBinding;

    public IBinding<Vector2>? DirectionBinding
    {
        get => _directionBinding;
        set
        {
            if (_directionBinding != null) _directionBinding.Changed -= ChangeDirection;
            _directionBinding = value;
            if (_directionBinding != null) _directionBinding.Changed += ChangeDirection;
        }
    }

    private void ChangeDirection(IInputDevice? device, Vector2 value) => _direction = value;

    public float Speed = 1;
    public Box2 Borders = new(new Vector2(0, 0), new Vector2(1, 1));
    
    private Vector2 _direction = Vector2.Zero;
    private Vector2 _position;

    public override void OnUpdateScene(float deltaTime)
    {
        if (_direction.Length < 1e-3f) return;
        _position += _direction * (Speed * deltaTime);
        _position = Vector2.ComponentMax(
            Borders.Min,
            Vector2.ComponentMin(
                Borders.Max,
                _position
            )
        );
        Changed?.Invoke(null, _position);
    }


    public event Action<IInputDevice?, Vector2>? Changed;
}