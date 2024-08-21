using IgdrasilEngine.Engine.Graphics.Structures;

namespace IgdrasilEngine.Engine.Encoding;

public class SpiritImageCodec
{
    private static readonly byte[] Verifier = "sic"u8.ToArray();
    // Pattern - 18 bits
    private static readonly int PatternCount = 7;
    private static readonly bool[,] Patterns =
    {
        {false, false, false, false},
        {false, false, true, true},
        {false, true, false, true},
        {true, false, false, false},
        {false, true, false, false},
        {false, false, true, false},
        {false, false, false, true}
    };
    
    public int AlphaBits { get; set; } = 4;
    public int AlphaMultiplierBits { get; set; } = 2;
    
    public int ColorBits { get; set; } = 6;
    public int LuminanceBits { get; set; } = 8;
    
    public Stream Encode(RawImage image)
    {
        var stream = new MemoryStream();
        stream.Write(Verifier);
        stream.Write(BitConverter.GetBytes(image.Width));
        stream.Write(BitConverter.GetBytes(image.Height));

        var lMul = (1 << LuminanceBits) - 1;
        var cMul = (1 << ColorBits) - 1;
        var aMul = (1 << AlphaBits) - 1;
        var amMul = (1 << AlphaMultiplierBits) - 1;
        var amFactor = amMul / 3;
        
        long buff = 0;
        var pos = 0;
        var block = new (float, float, float)[4, 4];
        var avg = new float[3, 4];
        for (var by = 0; by < image.Height; by += 4)
        for (var bx = 0; bx < image.Width; bx += 4)
        {
            for (var y = 0; y < 4; y++)
            for (var x = 0; x < 4; x++)
            {
                if (bx + x >= image.Width || by + y >= image.Height)
                {
                    block[x, y] = (0.5f, 0.5f, 0.5f);
                    WriteDataWithShift(stream, 0, LuminanceBits, ref buff, ref pos);
                    continue;
                }
                var i = (bx + x + (by + y) * image.Width) * 4;
                var r = (float) image.Data[i] / 255;
                var g = (float) image.Data[i + 1] / 255;
                var b = (float) image.Data[i + 2] / 255;

                var l = 0.2126f * r + 0.7152f * g + 0.0722f * b;
                block[x, y] = (
                    ((b - l) / 0.9278f + 1) * 0.5f,
                    ((r - l) / 0.7874f + 1) * 0.5f,
                    (float) image.Data[i + 3] / 255
                );
                WriteDataWithShift(stream, (int)(lMul * l), LuminanceBits, ref buff, ref pos);
            }
            var index = SelectBestPattern(block);
            var pattern = Pattern(index);
            WriteDataWithShift(stream, index, 18, ref buff, ref pos);
            for (var y = 0; y < 4; y++)
            for (var x = 0; x < 4; x++)
            {
                avg[pattern[x, y], 0] += block[x, y].Item1;
                avg[pattern[x, y], 1] += block[x, y].Item2;
                avg[pattern[x, y], 2] += block[x, y].Item3;
                avg[pattern[x, y], 3]++;
            }
            
            for (var i = 0; i < 3; i++)
            {
                if (avg[i, 3] != 0)
                {
                    avg[i, 0] /= avg[i, 3];
                    avg[i, 1] /= avg[i, 3];
                    avg[i, 2] /= avg[i, 3];
                }
                WriteDataWithShift(stream, (int)(cMul * avg[i, 0]), ColorBits, ref buff, ref pos);
                WriteDataWithShift(stream, (int)(cMul * avg[i, 1]), ColorBits, ref buff, ref pos);
                WriteDataWithShift(stream, (int)(aMul * avg[i, 2]), AlphaBits, ref buff, ref pos);
            }
            
            for (var y = 0; y < 4; y++)
            for (var x = 0; x < 4; x++)
            {
                var mul = block[x, y].Item3;
                if (avg[pattern[x, y], 2] != 0) mul /= avg[pattern[x, y], 2];
                mul = amFactor * (2 * MathF.Max(0.5f, MathF.Min(2f, mul)) - 1);
                WriteDataWithShift(stream, (int) MathF.Round(mul), AlphaMultiplierBits, ref buff, ref pos);
            }
        }
        stream.WriteByte((byte)(buff & 0b1111_1111));
        stream.Position = 0;
        return stream;
    }

    private static void WriteDataWithShift(MemoryStream stream, 
        long value, int shift, ref long buff, ref int pos)
    {
        buff |= value << pos;
        pos += shift;
        while (pos >= 8)
        {
            stream.WriteByte((byte)(buff & 0b1111_1111));
            buff >>>= 8;
            pos -= 8;
        }
        // stream.Write(BitConverter.GetBytes(value), 0, (shift + 7) >>> 3);
    }

    public RawImage Decode(Stream stream)
    {
        if (Verifier.Any(v => stream.ReadByte() != v))
            throw new FormatException("Codec signature mismatch!");
        
        var buffer = new byte[1024];
        stream.Read(buffer, 0, 4);
        var width = BitConverter.ToUInt32(buffer, 0);
        stream.Read(buffer, 0, 4);
        var height = BitConverter.ToUInt32(buffer, 0);
        var data = new byte[4 * width * height];
        
        var lMul = (1 << LuminanceBits) - 1;
        var cMul = (1 << ColorBits) - 1;
        var aMul = (1 << AlphaBits) - 1;
        var amMul = (1 << AlphaMultiplierBits) - 1;
        var amFactor = amMul / 3;
        
        var pos = 0;
        long buff = 0;
        var lightness = new float[4, 4];
        var colors = new (float, float, float)[3];
        for (var by = 0; by < height; by += 4)
        for (var bx = 0; bx < width; bx += 4)
        {
            for (var y = 0; y < 4; y++)
            for (var x = 0; x < 4; x++)
                lightness[x, y] = (float) ReadDataOfSize(stream, LuminanceBits, ref buff, ref pos) / lMul;
            
            var patternIndex = (int)ReadDataOfSize(stream, 18, ref buff, ref pos);
            var pattern = Pattern(patternIndex);
            
            for (var i = 0; i < 3; i++)
                colors[i] = (
                    (float) ReadDataOfSize(stream, ColorBits, ref buff, ref pos) / cMul, 
                    (float) ReadDataOfSize(stream, ColorBits, ref buff, ref pos) / cMul, 
                    (float) ReadDataOfSize(stream, AlphaBits, ref buff, ref pos) / aMul
                );
            
            for (var y = 0; y < 4; y++)
            for (var x = 0; x < 4; x++)
            {
                if (bx + x >= width || by + y >= height) continue;
                var am = (float)ReadDataOfSize(stream, AlphaMultiplierBits, ref buff, ref pos) / amFactor;
                var mul = 0.5f * (am + 1);

                var l = lightness[x, y];
                var u = (colors[pattern[x, y]].Item1 * 2 - 1) * 0.9278f;
                var v = (colors[pattern[x, y]].Item2 * 2 - 1) * 0.7874f;
                var t = MathF.Max(0, MathF.Min(1, colors[pattern[x, y]].Item3 * mul));

                var i = (bx + x + (by + y) * width) * 4;
                data[i] = (byte)((l + v) * 255);
                data[i + 1] = (byte)((l - (0.2126f * v + 0.0722f * u) / 0.7152f) * 255);
                data[i + 2] = (byte)((l + u) * 255);
                data[i + 3] = (byte)(t * 255);
            }
        }

        return new RawImage(width, height, data);
    }
    
    private static long ReadDataOfSize(Stream stream,
        int size, ref long buff, ref int pos)
    {
        while (pos < size)
        {
            buff |= (uint)(stream.ReadByte() << pos);
            pos += 8;
        }
        var value = buff & ((1 << (size + 1)) - 1);
        buff >>>= size;
        pos -= size;
        return value;
        // var data = new byte[(size + 7) >>> 3];
        // var s = stream.Read(data);
        // return s switch
        // {
        //     1 => data[0],
        //     2 => BitConverter.ToInt16(data, 0),
        //     4 => BitConverter.ToInt32(data, 0),
        //     _ => BitConverter.ToInt64(data.Concat(new byte[int.Max(1, 8 - s)]).ToArray(), 0)
        // };
    }

    private static int[,] Pattern(int index)
    {
        var p = new int[4, 3];
        var div = 1;
        for (var i = 0; i < 4; i++)
        {
            p[i, 0] = index % PatternCount;
            index /= PatternCount;
            
            p[i, 1] = index % 3;
            p[i, 2] = (p[i, 1] + 1) % 3;
            index /= 3;
        }

        var pattern = new int[4, 4];
        for (var by = 0; by < 2; by++)
        for (var bx = 0; bx < 2; bx++)
        {
            var block = bx + by * 2;
            for (var y = 0; y < 2; y++)
            for (var x = 0; x < 2; x++)
                pattern[bx * 2 + x, by * 2 + y] = 
                    Patterns[p[block, 0], x + y * 2] ? p[block, 2] : p[block, 1];
        }

        return pattern;
    }

    private static int SelectBestPattern((float, float, float)[,] block)
    {
        // var blocks = new (int, float[,])[2, 2];
        // var variants = new float[2,4];
        //
        // float min;
        // // Subsection selection
        // for (var by = 0; by < 2; by++)
        // for (var bx = 0; bx < 2; bx++)
        // {
        //     min = float.MaxValue;
        //     for (var i = 0; i < PatternCount; i++)
        //     {
        //         for (var j = 0; j < 2; j++)
        //         for (var k = 0; k < 4; k++)
        //             variants[j, k] = 0;
        //
        //         for (var y = 0; y < 2; y++)
        //         for (var x = 0; x < 2; x++)
        //         {
        //             var pos = Patterns[i, x + y * 2] ? 1 : 0;
        //             var (u, v, a) = block[x + bx * 2, y + by * 2];
        //             variants[pos, 0] += u;
        //             variants[pos, 1] += v;
        //             variants[pos, 2] += a;
        //             variants[pos, 3] += 1;
        //         }
        //
        //         for (var j = 0; j < 2; j++)
        //         {
        //             if (variants[j, 3] == 0) continue;
        //             for (var k = 0; k < 3; k++)
        //                 variants[j, k] /= variants[j, 3];
        //         }
        //
        //         var error = 0f;
        //         for (var y = 0; y < 2; y++)
        //         for (var x = 0; x < 2; x++)
        //         {
        //             var pos = Patterns[i, x + y * 2] ? 1 : 0;
        //             var (u, v, a) = block[x + bx * 2, y + by * 2];
        //             var du = variants[pos, 0] - u;
        //             var dv = variants[pos, 1] - v;
        //             var da = variants[pos, 2] - a;
        //             error += du * du + dv * dv + da * da;
        //         }
        //
        //         if (error >= min) continue;
        //         min = error;
        //         blocks[bx, by] = (i, new[,] {
        //             { variants[0, 0], variants[0, 1], variants[0, 2] },
        //             { variants[1, 0], variants[1, 1], variants[1, 2] }
        //         });
        //     }
        // }
        //
        // // Mapping selection
        // var iMin = 0;
        // min = float.MaxValue;
        // var avg = new float[3,4];
        // for (var i = 0; i < 81; i++)
        // {
        //     var rem = i;
        //     for (var by = 0; by < 2; by++)
        //     for (var bx = 0; bx < 2; bx++)
        //     {
        //         var b = rem % 3;
        //         rem /= 3;
        //         
        //         var colors = blocks[bx, by].Item2;
        //         for (var j = 0; j < 2; j++)
        //         for (var k = 0; k < 3; k++)
        //         {
        //             var pos = (b + j) % 3;
        //             avg[pos, k] += colors[j, k];
        //             avg[pos, 3] += 1;
        //         }
        //     }
        //
        //     for (var j = 0; j < 3; j++)
        //     {
        //         if (avg[j, 3] == 0) continue; 
        //         for (var k = 0; k < 3; k++)
        //             avg[j, k] /= avg[j, 3];
        //     }
        //
        //     var error = 0f;
        //     rem = i;
        //     for (var by = 0; by < 2; by++)
        //     for (var bx = 0; bx < 2; bx++)
        //     {
        //         var b = i % 3;
        //         rem /= 3;
        //         
        //         var colors = blocks[bx, by].Item2;
        //         for (var j = 0; j < 2; j++)
        //         for (var k = 0; k < 3; k++)
        //         {
        //             var delta = avg[(b + j) % 3, k] - colors[j, k];
        //             error += delta * delta;
        //         }
        //     }
        //     
        //     if (error >= min) continue;
        //     min = error;
        //     iMin = i;
        // }
        //
        // var code = 0;
        // for (var by = 0; by < 2; by++)
        // for (var bx = 0; bx < 2; bx++)
        // {
        //     var b = iMin % 3;
        //     iMin /= 3;
        //
        //     code *= 3;
        //     code += b;
        //     code *= PatternCount;
        //     code += blocks[bx, by].Item1;
        // }
        // return code;
        return 0;
    }
}