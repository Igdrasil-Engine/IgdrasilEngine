using IgdrasilEngine.Engine.Mathematics.Boxes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input.Bindings.Other;

public class VirtualPointer : ECS.System, IBinding<FVector2>
{
    private  IBinding<FVector2>? _positionBinding; 
    public IBinding<FVector2>? PositionBinding
    {
        get => _positionBinding;
        set
        {
            if (_positionBinding != null) _positionBinding.Changed -= ChangePosition;
            _positionBinding = value;
            if (_positionBinding != null) _positionBinding.Changed += ChangePosition;
        }
    }

    private void ChangePosition(IInputDevice? device, FVector2 value)
    {
        _position = value;
        PositionCheck();
    }

    private  IBinding<FVector2>? _directionBinding;
    public IBinding<FVector2>? DirectionBinding
    {
        get => _directionBinding;
        set
        {
            if (_directionBinding != null) _directionBinding.Changed -= ChangeDirection;
            _directionBinding = value;
            if (_directionBinding != null) _directionBinding.Changed += ChangeDirection;
        }
    }

    private void ChangeDirection(IInputDevice? device, FVector2 value) => _direction = value;

    public float Speed = 1;
    public bool ResetChanges = true;
    public FBox2 Borders = new(new FVector2(0, 0), new FVector2(1, 1));
    
    private FVector2 _direction = FVector2.Zero;
    private FVector2 _position;

    public override void OnUpdateScene(float deltaTime)
    {
        _position += _direction * (Speed * deltaTime);
        PositionCheck();
        if (ResetChanges) _direction = FVector2.Zero;
    }

    private void PositionCheck()
    {
        _position = FVector2.ComponentMax(
            Borders.Min,
            FVector2.ComponentMin(
                Borders.Max,
                _position
            )
        );
        Changed?.Invoke(null, _position);
    }


    public event Action<IInputDevice?, FVector2>? Changed;
}