using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Physics.Components;

public class BoxCollider : AbstractBoxCollider
{
    private Entity? _entity;
    
    public override Entity? Entity
    {
        get => _entity;
        internal set
        {
            var transform = _entity?.GetFirstComponent<Transform>();
            if (transform != null) transform.Changed -= OnChange;

            _entity = value;
            
            transform = _entity?.GetFirstComponent<Transform>();
            if (transform is not null) transform.Changed += OnChange;
        }
    }

    protected override Matrix3x3 BaseTransform => 
        _entity?.GetFirstComponent<Transform>()?.ToMatrix() ?? Matrix3x3.Identity;

    protected override Entity? Source => Entity;

    private void OnChange()
    {
        Location?.Relocate();
    }
}