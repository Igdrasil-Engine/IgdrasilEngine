using IgdrasilEngine.Engine.ECS;
using Silk.NET.OpenAL;

namespace IgdrasilEngine.Engine.Audio.Systems;

public class AudioListener : ECS.System
{
    public override void OnUpdate(Entity entity, float deltaTime)
    {
        if (entity.TryGetComponent<Transform>(out var transform))
            AudioSystem.SetListenerProperty(ListenerVector3.Position, transform.Position);
    }
}