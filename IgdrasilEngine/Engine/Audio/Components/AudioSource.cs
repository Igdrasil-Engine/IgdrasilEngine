using IgdrasilEngine.Engine.ECS;
using Silk.NET.OpenAL;

namespace IgdrasilEngine.Engine.Audio.Components;

public class AudioSource : Component
{
    public bool PlayOnLoad { get; set; } = false;
    public List<AudioClip> Clips { get; } = new();

    
    protected internal uint id;
    protected internal bool _isPropertiesChanged = true;

    public void Play()
    {
        if (_isPropertiesChanged)
        {
            // TODO: Update Properties
            
        }
        switch (Clips.Count)
        {
            case 0:
                return;
            case 1:
                AudioSystem.SetSourceProperty(id, SourceInteger.Buffer, Clips[0].ID);
                break;
            default:
                AudioSystem.SourceQueueBuffers(id, Clips.Select(clip => clip.ID).ToArray());
                break;
        }
        AudioSystem.Play(id);
    }
    public void Pause()
    {
        AudioSystem.Pause(id);
    }
    public void Rewind()
    {
        AudioSystem.Rewind(id);
    }
    public void Stop()
    {
        AudioSystem.Stop(id);
    }
}