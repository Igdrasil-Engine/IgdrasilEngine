using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Transformables;
using Silk.NET.OpenAL;

namespace IgdrasilEngine.Engine.Audio.Systems;

public class AudioListener : ECS.System
{
    public override void OnUpdate(Entity entity, float deltaTime)
    {
        if (entity.TryGetComponent<FTransform3D>(out var transform))
            AudioSystem.SetListenerProperty(ListenerVector3.Position, transform.Position);
    }
}