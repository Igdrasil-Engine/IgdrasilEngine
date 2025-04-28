using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.Math.Vectors;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace TestEnvironment;

public class Rotor : IgdrasilEngine.Engine.ECS.System
{
    public override void OnUpdate(Entity entity, float deltaTime)
    {
        if (!entity.TryGetComponent<Transform>(out var transform)) return;
        transform.Rotation *= new Quaternion(Vector3.Forward, deltaTime);
        Thread.Sleep(Random.Shared.NextInt(10, 100));
    }
}