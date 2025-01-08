using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Other;

public class VirtualPointer : ECS.System, IBinding<Vector2>
{
    private  IBinding<Vector2>? _positionBinding; 
    public IBinding<Vector2>? PositionBinding
    {
        get => _positionBinding;
        set
        {
            if (_positionBinding != null) _positionBinding.Changed -= ChangePosition;
            _positionBinding = value;
            if (_positionBinding != null) _positionBinding.Changed += ChangePosition;
        }
    }

    private void ChangePosition(IInputDevice? device, Vector2 value)
    {
        _position = value;
        PositionCheck();
    }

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
    public bool ResetChanges = true;
    public Box2 Borders = new(new Vector2(0, 0), new Vector2(1, 1));
    
    private Vector2 _direction = Vector2.Zero;
    private Vector2 _position;

    public override void OnUpdateScene(float deltaTime)
    {
        _position += _direction * (Speed * deltaTime);
        PositionCheck();
        if (ResetChanges) _direction = Vector2.Zero;
    }

    private void PositionCheck()
    {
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