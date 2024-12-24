using IgdrasilEngine.Engine.Audio.Components;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;
using Silk.NET.OpenAL;

namespace IgdrasilEngine.Engine.Audio.Systems;

public class AudioListener : ECS.System
{
    public override void OnUpdate(Entity entity, float deltaTime)
    {
        var listener = entity.GetFirstComponent<AudioListenerData>();
        if (listener == null) return;
        
        var transform = entity.GetFirstComponent<Transform>();
        if (transform != null)
        {
            AudioSystem.SetListenerProperty(ListenerVector3.Position, new Vector3(
                transform.Position.X,
                transform.Position.Y,
                listener.ZIndex
            ));
        }
        
        // TODO: Physics engine velocity handling
    }
}