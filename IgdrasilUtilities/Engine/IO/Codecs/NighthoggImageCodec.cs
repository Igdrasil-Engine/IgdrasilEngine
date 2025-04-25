using System.IO.Compression;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;
using static System.Text.Encoding;

namespace IgdrasilEngine.Engine.IO.Codecs;

public class NighthoggImageCodec
{
    public const string FormatName = "nhi";
    private static readonly byte[] Verifier = UTF8.GetBytes(FormatName).ToArray();
    private const int PatternCount = 15;
    private static readonly int PatternBits = (int) MathF.Ceiling(
        MathF.Log2(PatternCount));

    private static readonly int[,] Patterns =
    {
        {0, 0, 0, 0},
        {1, 0, 0, 0},
        {0, 1, 0, 0},
        {0, 0, 1, 0},
        {0, 0, 0, 1},
        {0, 0, 1, 1},
        {0, 1, 0, 1},
        {0, 1, 1, 0},
        {1, 0, 0, 1},
        
        {0, 1, 1, 2},
        {1, 0, 2, 1},
        
        {0, 2, 1, 1},
        {0, 0, 2, 1},
        {0, 1, 2, 1},
        {0, 2, 0, 1}
    };
    
    public int AlphaBits { get; set; } = 4;
    public int AlphaMultiplierBits { get; set; } = 2;
    
    public int ColorBits { get; set; } = 6;
    public int LuminanceBits { get; set; } = 8;
    public CompressionHelper.CompressionMethod Method { get; set; } = CompressionHelper.CompressionMethod.Deflate;
    
    public byte[] Encode(RawImage image)
    {
        var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(Verifier);
        writer.Write(image.Width);
        writer.Write(image.Height);

        var lMul = (1 << LuminanceBits) - 1;
        var cMul = (1 << ColorBits) - 1;
        var aMul = (1 << AlphaBits) - 1;
        var amMul = (1 << AlphaMultiplierBits) - 1;
        var amFactor = (float) amMul / 3;
        
        long buff = 0;
        var pos = 0;
        var block = new (float, float, float, float)[4, 4];
        var avg = new float[3, 4];
        for (var by = 0; by < image.Height; by += 2)
        for (var bx = 0; bx < image.Width; bx += 2)
        {
            for (var i = 0; i < 3; i++)
            for (var j = 0; j < 4; j++) 
                avg[i, j] = 0;
            

            for (var y = 0; y < 2; y++)
            for (var x = 0; x < 2; x++)
            {
                if (bx + x >= image.Width || by + y >= image.Height)
                {
                    block[x, y] = (0f, 0f, 0.5f, 0.5f);
                    WriteDataWithShift(writer, 0, LuminanceBits, ref buff, ref pos);
                    continue;
                }
                var i = (bx + x + (by + y) * image.Width) * 4;
                var r = (float) image.Data[i] / 255;
                var g = (float) image.Data[i + 1] / 255;
                var b = (float) image.Data[i + 2] / 255;

                var l = 0.2126f * r + 0.7152f * g + 0.0722f * b;
                block[x, y] = (
                    l,
                    ((b - l) / 0.9278f + 1) * 0.5f,
                    ((r - l) / 0.7874f + 1) * 0.5f,
                    (float) image.Data[i + 3] / 255
                );
                WriteDataWithShift(writer, (int)(lMul * l), LuminanceBits, ref buff, ref pos);
            }
            var index = SelectBestPattern(block);
            var (pattern, count) = Pattern(index);
            WriteDataWithShift(writer, index, PatternBits, ref buff, ref pos);
            for (var y = 0; y < 2; y++)
            for (var x = 0; x < 2; x++)
            {
                var (_, u, v, a) = block[x, y];
                avg[pattern[x, y], 0] += u * a;
                avg[pattern[x, y], 1] += v * a;
                avg[pattern[x, y], 2] += a * a;
                avg[pattern[x, y], 3] += a;
            }
            
            for (var i = 0; i < count; i++)
            {
                if (avg[i, 3] != 0)
                {
                    avg[i, 0] /= avg[i, 3];
                    avg[i, 1] /= avg[i, 3];
                    avg[i, 2] /= avg[i, 3];
                }
                WriteDataWithShift(writer, (int)(cMul * avg[i, 0]), ColorBits, ref buff, ref pos);
                WriteDataWithShift(writer, (int)(cMul * avg[i, 1]), ColorBits, ref buff, ref pos);
                WriteDataWithShift(writer, (int)(aMul * avg[i, 2]), AlphaBits, ref buff, ref pos);
            }
            
            for (var y = 0; y < 2; y++)
            for (var x = 0; x < 2; x++)
            {
                var alpha = block[x, y].Item4;
                if (avg[pattern[x, y], 2] != 0) alpha /= avg[pattern[x, y], 2];
                alpha = amFactor * (1.5f * MathF.Max(0f, MathF.Min(2f, alpha)));
                WriteDataWithShift(writer, (int) MathF.Round(alpha + 1e-3f), AlphaMultiplierBits, ref buff, ref pos);
            }
        }
        if (buff != 0) stream.WriteByte((byte)(buff & 0b1111_1111));
        return CompressionHelper.Compress(stream.ToArray(), CompressionLevel.Optimal, Method);
    }

    public RawImage Decode(byte[] imageData)
    {
        using var stream = new MemoryStream(CompressionHelper.Decompress(imageData, Method));
        using var reader = new BinaryReader(stream);
        if (Verifier.Any(v => reader.ReadByte() != v))
            throw new FormatException("Codec signature mismatch!");
        
        var width = reader.ReadUInt32();
        var height = reader.ReadUInt32();
        var data = new byte[4 * width * height];
        
        var lMul = (1 << LuminanceBits) - 1;
        var cMul = (1 << ColorBits) - 1;
        var aMul = (1 << AlphaBits) - 1;
        var amMul = (1 << AlphaMultiplierBits) - 1;
        var amFactor = (float) amMul / 3;
        
        var pos = 0;
        long buff = 0;
        var lightness = new float[2, 2];
        var colors = new (float, float, float)[3];
        for (var by = 0; by < height; by += 2)
        for (var bx = 0; bx < width; bx += 2)
        {
            for (var y = 0; y < 2; y++)
            for (var x = 0; x < 2; x++)
                lightness[x, y] = (float) ReadDataOfSize(reader, LuminanceBits, ref buff, ref pos) / lMul;
            
            var patternIndex = (int)ReadDataOfSize(reader, PatternBits, ref buff, ref pos);
            var (pattern, count) = Pattern(patternIndex);
            
            for (var i = 0; i < count; i++)
                colors[i] = (
                    (float) ReadDataOfSize(reader, ColorBits, ref buff, ref pos) / cMul, 
                    (float) ReadDataOfSize(reader, ColorBits, ref buff, ref pos) / cMul, 
                    (float) ReadDataOfSize(reader, AlphaBits, ref buff, ref pos) / aMul
                );
            
            for (var y = 0; y < 2; y++)
            for (var x = 0; x < 2; x++)
            {
                if (bx + x >= width || by + y >= height) continue;
                var am = ReadDataOfSize(reader, AlphaMultiplierBits, ref buff, ref pos) / amFactor;
                var mul = 2f * am / 3;

                var l = lightness[x, y];
                var u = (colors[pattern[x, y]].Item1 * 2 - 1) * 0.9278f;
                var v = (colors[pattern[x, y]].Item2 * 2 - 1) * 0.7874f;
                var t = MathF.Max(0, MathF.Min(1, colors[pattern[x, y]].Item3 * mul));

                var i = (bx + x + (by + y) * width) * 4;

                var r = MathF.Max(0, MathF.Min(1, l + v));
                var g = MathF.Max(0, MathF.Min(1, l - (0.2126f * v + 0.0722f * u) / 0.7152f));
                var b = MathF.Max(0, MathF.Min(1, l + u));
                data[i] = (byte)(r * 255);
                data[i + 1] = (byte)(g * 255);
                data[i + 2] = (byte)(b * 255);
                data[i + 3] = (byte)(t * 255);
                
                // Debug
                // data[i] = data[i + 1] = data[i + 2] = (byte)(pattern[x, y] * 85);
                // data[i + 3] = 255;
            }
        }

        return new RawImage(width, height, data);
    }
    
    
    private static void WriteDataWithShift(BinaryWriter stream, 
        long value, int shift, ref long buff, ref int pos)
    {
        buff |= value << pos;
        pos += shift;
        while (pos >= 8)
        {
            stream.Write((byte)(buff & 0b1111_1111));
            buff >>>= 8;
            pos -= 8;
        }
        
        // stream.Write(BitConverter.GetBytes(value));
    }
    private static long ReadDataOfSize(BinaryReader stream,
        int size, ref long buff, ref int pos)
    {
        while (pos < size)
        {
            buff |= (uint)(stream.ReadByte() << pos);
            pos += 8;
        }
        var value = buff & ((1 << size) - 1);
        buff >>>= size;
        pos -= size;
        return value;
        
        // var data = new byte[8];
        // stream.Read(data);
        // return BitConverter.ToInt64(data, 0);
    }

    private static (int[,], int) Pattern(int index)
    {
        var max = 0;
        var pattern = new int[2, 2];
        for (var y = 0; y < 2; y++)
        for (var x = 0; x < 2; x++)
        {
            var value = Patterns[index, x + y * 2];
            max = int.Max(max, value);
            pattern[x, y] = value;
        }

        return (pattern, max + 1);
    }

    private static int SelectBestPattern((float, float, float, float)[,] block)
    {
        // return 0;

        var variants = new float[3, 5];

        var min = float.MaxValue;
        var iMin = -1;
        for (var i = 0; i < PatternCount; i++)
        {
            for (var j = 0; j < 3; j++)
            for (var k = 0; k < 5; k++)
                variants[j, k] = 0;

            for (var y = 0; y < 2; y++)
            for (var x = 0; x < 2; x++)
            {
                var pos = Patterns[i, x + y * 2];
                var (l, u, v, a) = block[x, y];
                variants[pos, 0] += l * a;
                variants[pos, 1] += u * a;
                variants[pos, 2] += v * a;
                variants[pos, 3] += a * a;
                variants[pos, 4] += a;
            }

            for (var j = 0; j < 3; j++)
            {
                if (variants[j, 4] == 0) continue;
                for (var k = 0; k < 4; k++)
                    variants[j, k] /= variants[j, 4];
            }

            var error = 0f;
            var div = 0f;
            for (var y = 0; y < 2; y++)
            for (var x = 0; x < 2; x++)
            {
                var pos = Patterns[i, x + y * 2];
                var (l, u, v, a) = block[x, y];
                var dl = variants[pos, 0] - l;
                var du = variants[pos, 1] - u;
                var dv = variants[pos, 2] - v;
                var da = variants[pos, 3] - a;
                error += (dl * dl + du * du + dv * dv + da * da) * a;
                div += a;
            }

            if (div != 0) error /= div;

            if (error >= min) continue;
            min = error;
            iMin = i;
        }


        return iMin;
    }
}