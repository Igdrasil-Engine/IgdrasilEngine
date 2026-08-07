using IgdrasilEngine.Engine.Audio.Components;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Transformables;
using Silk.NET.OpenAL;

namespace IgdrasilEngine.Engine.Audio.Systems;

public class AudioPlayer : ECS.System
{
    public override void OnStart(Entity entity)
    {
        if (!entity.TryGetComponent<AudioSource>(out var audioSource)) return;
        audioSource.Id = AudioSystem.CreateSource();
        if (audioSource.PlayOnLoad) audioSource.Play();
    }

    public override void OnUpdate(Entity entity, float deltaTime)
    {
        if (!entity.TryGetComponent<AudioSource>(out var audioSource)) return;
        if (entity.TryGetComponent<FTransform3D>(out var transform))
            AudioSystem.SetSourceProperty(audioSource.Id, SourceVector3.Position, transform.Position);
    }

    public override void OnEnd(Entity entity)
    {
        var data = entity.GetComponent<AudioSource>();
        if (data == null) return;
        AudioSystem.DestroySource(data.Id);
    }
}