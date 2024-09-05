

using IgdrasilEngine.Engine.Audio.Components;

namespace IgdrasilEngine.Engine.Audio;

public class AudioClip
{
    private AudioFile _audioFile;
    public uint ID { get; }

    public AudioFile AudioFile
    {
        get => _audioFile;
        set
        {
            _audioFile = value;
            AudioSystem.BufferData(ID, _audioFile.Format, _audioFile.Data, _audioFile.SampleRate);
        }
    }
    
    public AudioClip(AudioFile audioFile)
    {
        ID = AudioSystem.CreateBuffer();
        AudioFile = audioFile;
    }
}