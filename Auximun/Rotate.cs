using IgdrasilEngine.Engine.Components;
using IgdrasilEngine.Engine.Core.ECS;

namespace Auximun;

public class Rotate : IgdrasilEngine.Engine.Core.ECS.System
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