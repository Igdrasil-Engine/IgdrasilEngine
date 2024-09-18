using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.IO.Encoding;
using Silk.NET.Core;
using Silk.NET.OpenCL;
using StbImageSharp;
using StbImageWriteSharp;
using RawImage = IgdrasilEngine.Engine.Graphics.Structures.RawImage;

namespace IgdrasilEngine.Editor.Assets;

public class ImageAsset
{
    [SerializableField("Codec")] public Codec ImageCodec { get; }
    [SerializableField] public uint Width { get; }
    [SerializableField] public uint Height { get; }
    [SerializableField] public byte[] Data { get; }

    public ImageAsset(RawImage image, Codec codec, Func<Codec, int[]> parameterSelector)
    {
        ImageCodec = codec;
        Width = image.Width;
        Height = image.Height;
        var parameters = parameterSelector.Invoke(codec);
        switch (codec)
        {
            case Codec.NIC:
            {
                var nic = new NighthoggImageCodec
                {
                    AlphaBits = parameters[0],
                    AlphaMultiplierBits = parameters[0],
                    ColorBits = parameters[0],
                    LuminanceBits = parameters[0]
                };
                var stream = nic.Encode(image);
                var buffer = new byte[stream.Length];
                stream.Write(buffer);
                Data = buffer;
                break;
            }
            case Codec.RAW:
            {
                Data = image.Data;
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
                image.SaveJpg(stream, parameters[0]);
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