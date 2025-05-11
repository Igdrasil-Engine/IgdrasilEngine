using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.Audio;

public class AudioClip : IPointable<uint>, IDisposable
{
    [SerializableField] private AudioFile _audioFile;
    private uint Id { get; }

    public AudioFile AudioFile
    {
        get => _audioFile;
        set
        {
            _audioFile = value;
            AudioSystem.BufferData(Id, _audioFile.Format, _audioFile.Data, _audioFile.SampleRate);
        }
    }

    private AudioClip()
    {
        Id = AudioSystem.CreateBuffer();
    }
    public AudioClip(AudioFile audioFile)
    {
        Id = AudioSystem.CreateBuffer();
        AudioFile = audioFile;
    }

    public uint GetPointer() => Id;

    public void Dispose() => AudioSystem.DestroyBuffer(Id);
}