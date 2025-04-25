using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Physics.Components;

public class BoxCollider2D : AbstractBoxCollider2D
{
    private Entity? _entity;
    
    public override Entity? Entity
    {
        get => _entity;
        protected set
        {
            var transform = _entity?.GetComponent<Transform>();
            if (transform != null) transform.OnChange.Remove(OnChangeInvoker);

            _entity = value;
            
            transform = _entity?.GetComponent<Transform>();
            if (transform is not null) transform.OnChange.Add(OnChangeInvoker);
        }
    }

    protected override Matrix3x3 BaseTransform => 
        Matrix3x3.Extract(_entity?.GetComponent<Transform>()?.ToMatrix() ?? Matrix4x4.Identity);

    protected override Entity? Source => Entity;

}