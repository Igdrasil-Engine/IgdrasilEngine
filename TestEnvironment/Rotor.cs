using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Transformables;

namespace TestEnvironment;

public class Rotor : IgdrasilEngine.Engine.ECS.System
{
    public override void OnUpdate(Entity entity, float deltaTime)
    {
        if (!entity.TryGetComponent<FTransform3D>(out var transform)) return;
        transform.Rotation *= new FQuaternion(FVector3.Right, deltaTime * 3);
    }
}