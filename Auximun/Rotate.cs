using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Objects.Components;

namespace Auximun;

public class Rotate : IgdrasilEngine.Engine.ECS.System
{
    public Rotate(bool parallelUpdate) : base(false, false, parallelUpdate)
    {
    }

    public override void Update(Entity entity, float deltaTime)
    {
        var transform = entity.GetFirstComponent<Transform>();
        if (transform == null) return;
        transform.Rotation += deltaTime * 36;
    }
}