using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using Silk.NET.OpenAL;

namespace IgdrasilEngine.Engine.Audio.Components;

public class AudioSource : Component
{
    public override Entity? Entity { get; internal set; }
    [SerializableField] public bool PlayOnLoad { get; set; } = false;
    [SerializableField] public List<AudioClip> Clips { get; } = new();

    
    protected internal uint Id;
    protected internal bool IsPropertiesChanged = true;

    public void Play()
    {
        if (IsPropertiesChanged)
        {
            // TODO: Update Properties
            
        }
        switch (Clips.Count)
        {
            case 0:
                return;
            case 1:
                AudioSystem.SetSourceProperty(Id, SourceInteger.Buffer, Clips[0].ID);
                break;
            default:
                AudioSystem.SourceQueueBuffers(Id, Clips.Select(clip => clip.ID).ToArray());
                break;
        }
        AudioSystem.Play(Id);
    }
    public void Pause()
    {
        AudioSystem.Pause(Id);
    }
    public void Rewind()
    {
        AudioSystem.Rewind(Id);
    }
    public void Stop()
    {
        AudioSystem.Stop(Id);
    }
}