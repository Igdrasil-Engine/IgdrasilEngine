using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using Silk.NET.OpenAL;

namespace IgdrasilEngine.Engine.Audio.Components;

public class AudioSource : Component
{
    public override Entity? Entity { get; protected set; }
    [SerializableField] public bool PlayOnLoad { get; set; } = false;
    [SerializableField] public List<AudioClip> Clips { get; } = [];
    

    [SerializableField("Volume")] private float _volume = 1;
    public float Volume
    {
        get => _volume;
        set
        {
            _volume = value;
            AudioSystem.SetSourceProperty(Id, SourceFloat.Gain, _volume);
        }
    }
    
    [SerializableField("Pitch")] private float _pitch = 1;
    public float Pitch
    {
        get => _pitch;
        set
        {
            _pitch = value;
            AudioSystem.SetSourceProperty(Id, SourceFloat.Pitch, _pitch);
        }
    }


    [SerializableField("Mixer")] private AudioMixer? _mixer;
    public AudioMixer? Mixer
    {
        get => _mixer;
        set
        {
            if (_mixer != null) _mixer.OnChanged -= OnChanged;
            _mixer = value;
            if (_mixer != null) _mixer.OnChanged += OnChanged;
        }
    }

    private void OnChanged()
    {
        if (_mixer == null) return;
        Volume = _mixer.Volume;
        Pitch = _mixer.Pitch;
    }

    protected internal uint Id;

    public void Play()
    {
        switch (Clips.Count)
        {
            case 0:
                return;
            case 1:
                AudioSystem.SetSourceProperty(Id, SourceInteger.Buffer, Clips[0].GetPointer());
                break;
            default:
                AudioSystem.SourceQueueBuffers(Id, Clips.Select(clip => clip.GetPointer()).ToArray());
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