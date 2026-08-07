using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Audio;

namespace IgdrasilEngine.Engine.IO.Assets;

public struct AudioAsset
{
    [SerializableField] public Codec AudioCodec { get; private set; }
    [SerializableField] public byte[] Data { get; private set; }
    [SerializableField] public int[] Parameters { get; private set; }

    public AudioAsset(AudioFile file, Codec codec, Func<Codec, int[]> parameterSelector)
    {
        AudioCodec = codec;
        
        Parameters = parameterSelector.Invoke(codec);
        Data = codec switch
        {
            Codec.WAV => file.EncodeWav(),
            Codec.MP3 => file.EncodeMp3(),
            Codec.VORBIS => file.EncodeVorbis(),
            Codec.OPUS => file.EncodeOpus(),
            Codec.FLAC => file.EncodeFlac(),
            _ => throw new ArgumentOutOfRangeException(nameof(codec), codec, null)
        };
    }

    public AudioFile Decode()
    {
        switch (AudioCodec)
        {
            case Codec.WAV:
            {
                using var stream = new MemoryStream(Data);
                return AudioFile.DecodeWav(stream);
            }
            case Codec.VORBIS:
            {
                using var stream = new MemoryStream(Data);
                return AudioFile.Decode(stream);
            }
            case Codec.OPUS:
            {
                using var stream = new MemoryStream(Data);
                return AudioFile.Decode(stream);
            }
            case Codec.FLAC:
            {
                using var stream = new MemoryStream(Data);
                return AudioFile.Decode(stream);
            }
            case Codec.MP3:
            {
                using var stream = new MemoryStream(Data);
                return AudioFile.Decode(stream);
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(AudioCodec), AudioCodec, null);
        }
    }
    
    public enum Codec
    {
        WAV,
        VORBIS,
        OPUS,
        FLAC,
        MP3
    }
}