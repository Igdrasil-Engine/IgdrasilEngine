using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Game.Components;

namespace IgdrasilEngine.Engine.Audio.Systems;

public class AudioUpdater : ECS.System
{
    public override void Update(Entity entity, float deltaTime)
    {
        var transform = entity.GetFirstComponent<Transform>();
        if (transform != null)
        {
            
            // TODO: Audio Listener
        }
    }
}