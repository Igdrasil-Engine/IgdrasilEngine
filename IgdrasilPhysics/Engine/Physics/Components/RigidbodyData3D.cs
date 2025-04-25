using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Physics.Components;

[Serializable, LimitCount]
public class RigidbodyData3D : Component
{
    private bool _isStatic;
    private float _mass = 1.0f;
    private Vector3 _velocity = Vector3.Zero;
    private Vector3 _acceleration = Vector3.Zero;
    
    public override Entity? Entity { get; protected set; }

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
    [SerializableField] public Vector3 Velocity
    {
        get => _velocity;
        set
        {
            _velocity = value;
            OnChange.Invoke(this);
        }
    }
    [SerializableField] public Vector3 Acceleration
    {
        get => _acceleration;
        set
        {
            _acceleration = value;
            OnChange.Invoke(this);
        }
    }

    public void AddForce(Vector3 force)
    {
        Acceleration += force / Mass;
    }
    public void AddImpulse(Vector3 impulse)
    {
        Velocity += impulse / Mass;
    }

}