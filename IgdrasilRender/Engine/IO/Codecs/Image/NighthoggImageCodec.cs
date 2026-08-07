using System.IO.Compression;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Utils.Compression;
using IgdrasilLogging.Engine.Logging;
using static System.Text.Encoding;

namespace IgdrasilEngine.Engine.IO.Codecs.Image;

/// <summary>
/// Кодек для кодирования и декодирования изображений в формате Nighthogg Image (NHI)
/// </summary>
public static class NighthoggImageCodec
{
    /// <summary>
    /// Имя формата изображения Nighthogg Image (NHI)
    /// </summary>
    public const string FormatName = "nhi";
    /// <summary>
    /// Проверочный массив байт для формата Nighthogg Image (NHI)
    /// </summary>
    private static readonly byte[] Verifier = UTF8.GetBytes(FormatName);
    /// <summary>
    /// Количество шаблонов кодирования
    /// </summary>
    private static readonly int[,] Patterns = {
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

    /// <summary>
    /// Количество битов для хранения индекса шаблона
    /// </summary>
    private static readonly int PatternBits = (int)MathF.Ceiling(
        MathF.Log2(Patterns.GetLength(0)));
    /// <summary>
    /// Количество шаблонов кодирования
    /// </summary>
    public static ILogger? Logger = Igdrasil.Logger;
    /// <summary>
    /// Количество шаблонов кодирования
    /// </summary>
    /// <param name="image">Входное изображение</param>
    /// <param name="colorBits">Биты для хранения цветовой информации</param>
    /// <param name="luminanceBits">Биты для хранения информации о яркости</param>
    /// <param name="alphaBits">Биты для хранения альфа-канала</param>
    /// <param name="alphaMultiplierBits">Биты для хранения множителя альфа-канала</param>
    /// <param name="compressionMethod">Метод сжатия</param>
    /// <returns>Закодированные данные изображения</returns>
    public static byte[] Encode(RawImage image, 
        byte colorBits = 6, byte luminanceBits = 8, 
        byte alphaBits = 4, byte alphaMultiplierBits = 2, 
        CompressionMethod compressionMethod = CompressionMethod.Deflate)
    {
        var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(Verifier);
        writer.Write(alphaBits);
        writer.Write(alphaMultiplierBits);
        writer.Write(colorBits);
        writer.Write(luminanceBits);
        writer.Write(image.Width);
        writer.Write(image.Height);

        var lMul = (1 << luminanceBits) - 1;
        var cMul = (1 << colorBits) - 1;
        var aMul = (1 << alphaBits) - 1;
        var amMul = (1 << alphaMultiplierBits) - 1;
        var amFactor = (float) amMul / 3;
        
        long buff = 0;
        var pos = 0;
        var block = new (float, float, float, float)[2, 2];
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
                    WriteDataWithShift(writer, 0, luminanceBits, ref buff, ref pos);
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
                WriteDataWithShift(writer, (int)(lMul * l), luminanceBits, ref buff, ref pos);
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
                WriteDataWithShift(writer, (int)(cMul * avg[i, 0]), colorBits, ref buff, ref pos);
                WriteDataWithShift(writer, (int)(cMul * avg[i, 1]), colorBits, ref buff, ref pos);
                WriteDataWithShift(writer, (int)(aMul * avg[i, 2]), alphaBits, ref buff, ref pos);
            }
            
            for (var y = 0; y < 2; y++)
            for (var x = 0; x < 2; x++)
            {
                var alpha = block[x, y].Item4;
                if (avg[pattern[x, y], 2] != 0) alpha /= avg[pattern[x, y], 2];
                alpha = amFactor * (1.5f * MathF.Max(0f, MathF.Min(2f, alpha)));
                WriteDataWithShift(writer, (int) MathF.Round(alpha + 1e-3f), alphaMultiplierBits, ref buff, ref pos);
            }
        }
        if (buff != 0) stream.WriteByte((byte)(buff & 0b1111_1111));
        return CompressionHelper.Compress(stream.ToArray(), CompressionLevel.Optimal, compressionMethod);
    }
    /// <summary>
    /// Декодирует изображение из формата Nighthogg Image (NHI)
    /// </summary>
    /// <param name="imageData">Закодированные данные изображения</param>
    /// <param name="compressionMethod">Метод сжатия</param>
    /// <returns>Декодированное изображение</returns>
    /// <exception cref="FormatException">Ошибка формата данных</exception>
    public static RawImage Decode(byte[] imageData, CompressionMethod compressionMethod = CompressionMethod.Deflate)
    {
        using var stream = new MemoryStream(CompressionHelper.Decompress(imageData, compressionMethod));
        using var reader = new BinaryReader(stream);
        if (Verifier.Any(v => reader.ReadByte() != v))
            throw new FormatException("Codec signature mismatch!");
        int alphaBits = reader.ReadByte();
        int alphaMultiplierBits = reader.ReadByte();
        int colorBits = reader.ReadByte();
        int luminanceBits = reader.ReadByte();
        var width = reader.ReadUInt32();
        var height = reader.ReadUInt32();
        var data = new byte[4 * width * height];
        
        var lMul = (1 << luminanceBits) - 1;
        var cMul = (1 << colorBits) - 1;
        var aMul = (1 << alphaBits) - 1;
        var amMul = (1 << alphaMultiplierBits) - 1;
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
                lightness[x, y] = (float) ReadDataOfSize(reader, luminanceBits, ref buff, ref pos) / lMul;
            
            var patternIndex = (int)ReadDataOfSize(reader, PatternBits, ref buff, ref pos);
            if ((uint)patternIndex >= (uint)Patterns.GetLength(0))
            {
                throw new FormatException(
                    $"Invalid pattern index: {patternIndex}.");
            }

            var (pattern, count) = Pattern(patternIndex);
            
            for (var i = 0; i < count; i++)
                colors[i] = (
                    (float) ReadDataOfSize(reader, colorBits, ref buff, ref pos) / cMul, 
                    (float) ReadDataOfSize(reader, colorBits, ref buff, ref pos) / cMul, 
                    (float) ReadDataOfSize(reader, alphaBits, ref buff, ref pos) / aMul
                );
            
            for (var y = 0; y < 2; y++)
            for (var x = 0; x < 2; x++)
            {
                var am = ReadDataOfSize(reader, alphaMultiplierBits, ref buff, ref pos) / amFactor;

                if (bx + x >= width || by + y >= height) continue;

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
    
    /// <summary>
    /// Записывает данные сдвинутыми битами в поток
    /// </summary>
    /// <param name="stream">Поток для записи</param>
    /// <param name="value">Значение для записи</param>
    /// <param name="shift">Количество бит для сдвига</param>
    /// <param name="buff">Буфер для хранения данных</param>
    /// <param name="pos">Позиция в буфере</param>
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
    /// <summary>
    /// Читает данные заданного размера из потока
    /// </summary>
    /// <param name="stream">Поток для чтения</param>
    /// <param name="size">Размер данных в битах</param>
    /// <param name="buff">Буфер для хранения данных</param>
    /// <param name="pos">Позиция в буфере</param>
    /// <returns>Прочитанные данные</returns>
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
    /// <summary>
    /// Получает шаблон по индексу
    /// </summary>
    /// <param name="index">Индекс шаблона</param>
    /// <returns>Шаблон и максимальное значение + 1</returns>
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
    /// <summary>
    /// Выбирает лучший шаблон для блока пикселей
    /// </summary>
    /// <param name="block">Блок пикселей</param>
    /// <returns>Индекс лучшего шаблона</returns>
    private static int SelectBestPattern((float, float, float, float)[,] block)
    {
        // return 0;

        var variants = new float[3, 5];

        var min = float.MaxValue;
        var iMin = -1;
        var patternCount = Patterns.GetLength(0);

        for (var i = 0; i < patternCount; i++)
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
