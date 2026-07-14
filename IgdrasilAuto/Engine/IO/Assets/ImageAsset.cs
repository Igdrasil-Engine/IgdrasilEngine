using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.Codecs;
using IgdrasilEngine.Engine.IO.Codecs.Image;
using IgdrasilEngine.Engine.Utils.Compression;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.IO.Assets;

public struct ImageAsset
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
                Data = NighthoggImageCodec.Encode(image, 
                    (byte)Parameters[0], (byte)Parameters[1], 
                    (byte)Parameters[2], (byte)Parameters[3]);
                break;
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
                using var stream = new MemoryStream();
                image.SavePng(stream);
                Data = stream.ToArray();
                break;
            }
            case Codec.JPEG:
            {
                using var stream = new MemoryStream();
                image.SaveJpg(stream, Parameters[0]);
                Data = stream.ToArray();
                break;
            }
            case Codec.BMP:
            {
                using var stream = new MemoryStream();
                image.SaveBmp(stream);
                Data = stream.ToArray();
                break;
            }
            case Codec.HDR:
            {
                using var stream = new MemoryStream();
                image.SaveHdr(stream);
                Data = stream.ToArray();
                break;
            }
            case Codec.TGA:
            {
                using var stream = new MemoryStream();
                image.SaveTga(stream);
                Data = stream.ToArray();
                break;
            }
            // case Codec.LRC:
            //     Data = LoraCrunchImageCodec.Encode([image], 
            //         Random.Shared, (uint)Parameters[0],
            //         (uint)Parameters[2],
            //         (float)Parameters[3] / 10_000,
            //         (byte) Parameters[4]);
            //     break;
            default:
                throw new ArgumentOutOfRangeException(nameof(codec), codec, null);
        }
    }

    public RawImage Decode()
    {
        switch (ImageCodec)
        {
            case Codec.NIC:
                return NighthoggImageCodec.Decode(Data);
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
            // case Codec.LRC:
            //     return LoraCrunchImageCodec.Decode(Data, 0);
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
        TGA = 6,
        LRC = 7,
    }
}