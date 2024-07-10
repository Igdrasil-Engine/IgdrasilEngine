using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Game.Components;

namespace Auximun;

public class Rotate : IgdrasilEngine.Engine.ECS.System
{
    [SerializableField] [EditInInspector] private readonly float _speed;
    public Rotate(bool parallel, float speed) : base(false, false, parallel)
    {
        _speed = speed;
    }

    public override void Update(Entity entity, float deltaTime)
    {
        var transform = entity.GetFirstComponent<Transform>();
        if (transform == null) return;
        transform.Rotation += deltaTime * _speed;
    }
}