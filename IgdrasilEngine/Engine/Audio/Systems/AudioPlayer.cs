using IgdrasilEngine.Engine.Audio.Components;
using IgdrasilEngine.Engine.ECS;

namespace IgdrasilEngine.Engine.Audio.Systems;

public class AudioPlayer : ECS.System
{
    public override void Start(Entity entity)
    {
        var data = entity.GetFirstComponent<AudioSource>();
        if (data == null) return;
        data.Id = AudioSystem.CreateSource();
        if (data.PlayOnLoad) data.Play();
    }

    public override void End(Entity entity)
    {
        var data = entity.GetFirstComponent<AudioSource>();
        if (data == null) return;
        AudioSystem.DestroySource(data.Id);
    }
}