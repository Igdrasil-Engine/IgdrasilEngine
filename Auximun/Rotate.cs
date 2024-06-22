using IgdrasilCore.Editor.Attributes;
using IgdrasilEngine.w_Old.Engine.ECS;
using IgdrasilEngine.w_Old.Engine.IO;
using IgdrasilEngine.w_Old.Structure.Objects.Components;

namespace Auximun;

public class Rotate : IgdrasilEngine.w_Old.Engine.ECS.System
{
    [SerializableField] [EditInInspector] private readonly float _speed;
    public Rotate(bool parallelUpdate, float speed) : base(false, false, parallelUpdate)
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