using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.Encoding;

namespace IgdrasilAuto.Editor.Packing.Assets;

internal struct ImageAsset
{
    [SerializableField("Codec")] public Codec ImageCodec { get; private set; }
    [SerializableField] public byte[] Data { get; private set; }
    [SerializableField] public int[] Parameters { get; private set; }

    public ImageAsset(RawImage image, Codec codec, Func<Codec, int[]> parameterSelector)
    {
        ImageCodec = codec;
        Parameters = parameterSelector.Invoke(codec);
        switch (codec)
        {
            case Codec.NIC:
            {
                var nic = new NighthoggImageCodec
                {
                    AlphaBits = Parameters[0],
                    AlphaMultiplierBits = Parameters[0],
                    ColorBits = Parameters[0],
                    LuminanceBits = Parameters[0]
                };
                var stream = nic.Encode(image);
                var buffer = new byte[stream.Length];
                stream.Write(buffer);
                Data = buffer;
                break;
            }
            case Codec.RAW:
            {
                using var steam = new MemoryStream();
                using var writer = new BinaryWriter(steam);
                writer.Write(image.Width);
                writer.Write(image.Height);
                writer.Write(image.Data);
                Data = steam.ToArray();
                break;
            }
            case Codec.PNG:
            {
                var stream = new MemoryStream();
                image.SavePng(stream);
                Data = stream.ToArray();
                break;
            }
            case Codec.JPEG:
            {
                var stream = new MemoryStream();
                image.SaveJpg(stream, Parameters[0]);
                Data = stream.ToArray();
                break;
            }
            case Codec.BMP:
            {
                var stream = new MemoryStream();
                image.SaveBmp(stream);
                Data = stream.ToArray();
                break;
            }
            case Codec.HDR:
            {
                var stream = new MemoryStream();
                image.SaveHdr(stream);
                Data = stream.ToArray();
                break;
            }
            case Codec.TGA:
            {
                var stream = new MemoryStream();
                image.SaveTga(stream);
                Data = stream.ToArray();
                break;
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(codec), codec, null);
        }
    }

    public RawImage Decode()
    {
        switch (ImageCodec)
        {
            case Codec.NIC:
            {
                var nic = new NighthoggImageCodec
                {
                    AlphaBits = Parameters[0],
                    AlphaMultiplierBits = Parameters[0],
                    ColorBits = Parameters[0],
                    LuminanceBits = Parameters[0]
                };
                using var stream = new MemoryStream(Data);
                return nic.Decode(stream);
            }
            case Codec.RAW:
            { 
                using var stream = new MemoryStream(Data);
                using var reader = new BinaryReader(stream);
                var width = reader.ReadUInt32();
                var height = reader.ReadUInt32();
                return new RawImage(width, height, reader.ReadBytes((int)(width * height * 4)));
            }
            case Codec.PNG:
            case Codec.JPEG:
            case Codec.BMP:
            case Codec.HDR:
            case Codec.TGA:
            {
                using var stream = new MemoryStream(Data);
                return new RawImage(stream);
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(ImageCodec), ImageCodec, null);
        }
    }

    public enum Codec
    {
        NIC = 0,
        RAW = 1,
        PNG = 2,
        JPEG = 3,
        BMP = 4,
        HDR = 5,
        TGA = 6
    }
}