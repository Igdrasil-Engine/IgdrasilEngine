using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Physics.Components;

namespace IgdrasilEngineEditor;

public class Rotate : IgdrasilEngine.Engine.ECS.System
{
    [SerializableField] [EditInInspector] private readonly float _speed;
    public Rotate(float speed)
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