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
        switch (codec)
        {
            // case Codec.NAC:
            // {
            //     var nac = new NighthoggAudioCodec();
            //     Data = nac.Encode(file);
            //     break;
            // }
            case Codec.WAV:
            {
                Data = file.EncodeWav();
                break;
            }
            case Codec.MP3:
            {
                Data = file.EncodeMp3();
                break;
            }
            case Codec.VORBIS:
            {
                Data = file.EncodeVorbis();
                break;
            }
            case Codec.OPUS:
            {
                Data = file.EncodeVorbis();
                break;
            }
            case Codec.FLAC:
            {
                Data = file.EncodeFlac();
                break;
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(codec), codec, null);
        }
    }

    public AudioFile Decode()
    {
        switch (AudioCodec)
        {
            // case Codec.NAC:
            // {
            //     var nic = new NighthoggAudioCodec();
            //     return nic.Decode(Data);
            // }
            case Codec.WAV:
            {
                using var stream = new MemoryStream(Data);
                return AudioFile.DecodeWav(stream) ?? throw new FormatException("Wrong codec!");
            }
            case Codec.VORBIS:
            {
                using var stream = new MemoryStream(Data);
                return AudioFile.DecodeVorbis(stream) ?? throw new FormatException("Wrong codec!");
            }
            case Codec.OPUS:
            {
                using var stream = new MemoryStream(Data);
                return AudioFile.DecodeOpus(stream) ?? throw new FormatException("Wrong codec!");
            }
            case Codec.FLAC:
            {
                using var stream = new MemoryStream(Data);
                return AudioFile.DecodeFlac(stream) ?? throw new FormatException("Wrong codec!");
            }
            case Codec.MP3:
            {
                using var stream = new MemoryStream(Data);
                return AudioFile.DecodeMp3(stream) ?? throw new FormatException("Wrong codec!");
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