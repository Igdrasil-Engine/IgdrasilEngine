using NAudio.Wave;
using NVorbis;
using Silk.NET.OpenAL;

namespace IgdrasilEngine.Engine.Audio;

public class AudioClip
{
    private readonly uint _id;
    public uint ID => _id;
    public AudioClip(Stream stream)
    {
        _id = AudioSystem.CreateBuffer();
        try {
            using var reader = new StreamMediaFoundationReader(stream);

            var audioData = new byte[reader.Length];
            reader.Read(audioData, 0, audioData.Length);
            var format = reader.WaveFormat.Channels switch
            {
                1 => reader.WaveFormat.BitsPerSample == 8 ? BufferFormat.Mono8 : BufferFormat.Mono16,
                2 => reader.WaveFormat.BitsPerSample == 8 ? BufferFormat.Stereo8 : BufferFormat.Stereo16,
                _ => throw new FormatException("Audio format is not supported!")
            };
            var sampleRate = reader.WaveFormat.SampleRate;

            AudioSystem.BufferData(_id, format, audioData, sampleRate);
            return;
        } catch (Exception) { }
        
        throw new FormatException("Audio format is not supported!");
    }
}