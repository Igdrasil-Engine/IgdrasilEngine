using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Systems;

namespace IgdrasilEngine.Engine.Physics.Components;

public class RigidbodyData : Component
{
    private bool _isStatic = false;
    private float _mass = 1.0f;
    private Vector2 _velocity = Vector2.Zero;
    private Vector2 _acceleration = Vector2.Zero;
    
    public override Entity? Entity { get; internal set; }

    [SerializableField]
    public bool IsStatic
    {
        get => _isStatic;
        set
        {
            _isStatic = value;
            OnChange.Invoke(this);
        }
    }
    [SerializableField] public float Mass
    {
        get => _mass;
        set
        {
            _mass = value;
            OnChange.Invoke(this);
        }
    }
    [SerializableField] public Vector2 Velocity
    {
        get => _velocity;
        set
        {
            _velocity = value;
            OnChange.Invoke(this);
        }
    }
    [SerializableField] public Vector2 Acceleration
    {
        get => _acceleration;
        set
        {
            _acceleration = value;
            OnChange.Invoke(this);
        }
    }

    public void AddForce(Vector2 force)
    {
        Acceleration += force / Mass;
    }
    public void AddImpulse(Vector2 impulse)
    {
        Velocity += impulse / Mass;
    }

}