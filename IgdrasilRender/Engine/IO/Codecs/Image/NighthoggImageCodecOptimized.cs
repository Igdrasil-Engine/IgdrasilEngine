using System.IO.Compression;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Mathematics;
using IgdrasilEngine.Engine.Utils.Compression;
using IgdrasilLogging.Engine.Logging;
using static System.Text.Encoding;

namespace IgdrasilEngine.Engine.IO.Codecs.Image;

/// <summary>
/// Оптимизированный кодек для кодирования и декодирования изображений в формате Nighthogg Image (NHI)
/// </summary>
public static class NighthoggImageCodecOptimized
{
    private readonly record struct EncodedBlockData(
        byte[] Bytes,
        int BitCount);

    /// <summary>
    /// Имя формата изображения Nighthogg Image (NHI)
    /// </summary>
    public const string FormatName = "nhi";
    
    /// <summary>
    /// Проверочный массив байт для формата Nighthogg Image (NHI)
    /// </summary>
    private static readonly byte[] Verifier = UTF8.GetBytes(FormatName);
    
    /// <summary>
    /// Шаблоны кодирования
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
    /// Кешированные паттерны (паттерн, количество цветов)
    /// </summary>
    private static readonly (int[,] pattern, int count)[] CachedPatterns;

    /// <summary>
    /// Количество битов для хранения индекса шаблона
    /// </summary>
    private static readonly int PatternBits = (int)MathF.Ceiling(MathF.Log2(Patterns.GetLength(0)));
    
    /// <summary>
    /// Логгер для кодека
    /// </summary>
    public static ILogger? Logger = Igdrasil.Logger;

    static NighthoggImageCodecOptimized()
    {
        // Предвычисляем паттерны
        int patternCount = Patterns.GetLength(0);
        CachedPatterns = new (int[,], int)[patternCount];
        
        for (int i = 0; i < patternCount; i++)
        {
            int max = 0;
            var pattern = new int[2, 2];
            for (int y = 0; y < 2; y++)
            for (int x = 0; x < 2; x++)
            {
                int value = Patterns[i, x + y * 2];
                max = int.Max(max, value);
                pattern[x, y] = value;
            }
            CachedPatterns[i] = (pattern, max + 1);
        }
    }

    /// <summary>
    /// Кодирует изображение в формат Nighthogg Image (NHI)
    /// </summary>
    /// <param name="image">Входное изображение</param>
    /// <param name="colorBits">Биты для хранения цветовой информации</param>
    /// <param name="luminanceBits">Биты для хранения информации о яркости</param>
    /// <param name="alphaBits">Биты для хранения альфа-канала</param>
    /// <param name="alphaMultiplierBits">Биты для хранения множителя альфа-канала</param>
    /// <param name="compressionMethod">Метод сжатия</param>
    /// <param name="useParallel">Использовать параллельную обработку блоков</param>
    /// <returns>Закодированные данные изображения</returns>
    public static byte[] Encode(RawImage image, 
        byte colorBits = 6, byte luminanceBits = 8, 
        byte alphaBits = 4, byte alphaMultiplierBits = 2, 
        CompressionMethod compressionMethod = CompressionMethod.Deflate,
        bool useParallel = true)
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

        int lMul = (1 << luminanceBits) - 1;
        int cMul = (1 << colorBits) - 1;
        int aMul = (1 << alphaBits) - 1;
        int amMul = (1 << alphaMultiplierBits) - 1;
        float amFactor = (float)amMul / 3;
        
        int blocksX = (int)((image.Width + 1) / 2);
        int blocksY = (int)((image.Height + 1) / 2);
        int totalBlocks = blocksX * blocksY;

        // Предварительно кодируем все блоки
        var blockData = new EncodedBlockData[totalBlocks];
        
        if (useParallel && totalBlocks > 100)
        {
            Parallel.For(0, totalBlocks, blockIdx =>
            {
                int bx = (blockIdx % blocksX) * 2;
                int by = (blockIdx / blocksX) * 2;
                blockData[blockIdx] = EncodeBlock(image, bx, by, lMul, cMul, aMul, amFactor, 
                    luminanceBits, colorBits, alphaBits, alphaMultiplierBits);
            });
        }
        else
        {
            for (int blockIdx = 0; blockIdx < totalBlocks; blockIdx++)
            {
                int bx = (blockIdx % blocksX) * 2;
                int by = (blockIdx / blocksX) * 2;
                blockData[blockIdx] = EncodeBlock(image, bx, by, lMul, cMul, aMul, amFactor,
                    luminanceBits, colorBits, alphaBits, alphaMultiplierBits);
            }
        }

        // Собираем все блоки в один поток
        long buff = 0;
        int pos = 0;
        foreach (var data in blockData)
        {
            WriteBlockData(
                writer,
                data,
                ref buff,
                ref pos);
        }
        
        if (buff != 0) 
            stream.WriteByte((byte)(buff & 0xFF));

        return CompressionHelper.Compress(stream.ToArray(), CompressionLevel.Optimal, compressionMethod);
    }

    /// <summary>
    /// Кодирует один блок 2×2
    /// </summary>
    private static EncodedBlockData EncodeBlock(RawImage image, int bx, int by,
        int lMul, int cMul, int aMul, float amFactor,
        int luminanceBits, int colorBits, int alphaBits, int alphaMultiplierBits)
    {
        var output = new List<byte>(32);
        long buff = 0;
        int pos = 0;

        // Используем stackalloc для временных данных
        Span<float> block = stackalloc float[16]; // 4 компоненты × 4 пикселя
        Span<float> avg = stackalloc float[12]; // 3 цвета × 4 компоненты
        avg.Clear();

        // Конвертируем пиксели в YUV + альфа
        for (int y = 0; y < 2; y++)
        for (int x = 0; x < 2; x++)
        {
            int idx = (x + y * 2) * 4;
            
            if (bx + x >= image.Width || by + y >= image.Height)
            {
                block[idx] = 0f;     // l
                block[idx + 1] = 0f; // u
                block[idx + 2] = 0.5f; // v
                block[idx + 3] = 0.5f; // a
                WriteDataWithShiftToList(output, 0, luminanceBits, ref buff, ref pos);
                continue;
            }
            
            int i = (bx + x + (by + y) * (int)image.Width) * 4;
            float r = image.Data[i] / 255f;
            float g = image.Data[i + 1] / 255f;
            float b = image.Data[i + 2] / 255f;

            float l = 0.2126f * r + 0.7152f * g + 0.0722f * b;
            block[idx] = l;
            block[idx + 1] = ((b - l) / 0.9278f + 1) * 0.5f; // u
            block[idx + 2] = ((r - l) / 0.7874f + 1) * 0.5f; // v
            block[idx + 3] = image.Data[i + 3] / 255f;      // a
            
            WriteDataWithShiftToList(output, (int)(lMul * l), luminanceBits, ref buff, ref pos);
        }

        // Выбираем лучший паттерн
        int patternIndex = SelectBestPattern(block);
        var (pattern, colorCount) = CachedPatterns[patternIndex];
        
        WriteDataWithShiftToList(output, patternIndex, PatternBits, ref buff, ref pos);

        // Вычисляем средние цвета для каждой группы
        for (int y = 0; y < 2; y++)
        for (int x = 0; x < 2; x++)
        {
            int pixelIdx = (x + y * 2) * 4;
            int colorIdx = pattern[x, y];
            int avgIdx = colorIdx * 4;
            
            float u = block[pixelIdx + 1];
            float v = block[pixelIdx + 2];
            float a = block[pixelIdx + 3];
            
            avg[avgIdx] += u * a;
            avg[avgIdx + 1] += v * a;
            avg[avgIdx + 2] += a * a;
            avg[avgIdx + 3] += a;
        }

        // Нормализуем и записываем средние цвета
        for (int i = 0; i < colorCount; i++)
        {
            int avgIdx = i * 4;
            if (avg[avgIdx + 3] > 0)
            {
                float invWeight = 1f / avg[avgIdx + 3];
                avg[avgIdx] *= invWeight;
                avg[avgIdx + 1] *= invWeight;
                avg[avgIdx + 2] *= invWeight;
            }
            
            WriteDataWithShiftToList(output, (int)(cMul * avg[avgIdx]), colorBits, ref buff, ref pos);
            WriteDataWithShiftToList(output, (int)(cMul * avg[avgIdx + 1]), colorBits, ref buff, ref pos);
            WriteDataWithShiftToList(output, (int)(aMul * avg[avgIdx + 2]), alphaBits, ref buff, ref pos);
        }

        // Записываем множители альфа
        for (int y = 0; y < 2; y++)
        for (int x = 0; x < 2; x++)
        {
            int pixelIdx = (x + y * 2) * 4;
            int colorIdx = pattern[x, y];
            int avgIdx = colorIdx * 4;
            
            float alpha = block[pixelIdx + 3];
            if (avg[avgIdx + 2] > 0) 
                alpha /= avg[avgIdx + 2];
            
            alpha = amFactor * (1.5f * MathUtils.Clamp(alpha, 0f, 2f));
            WriteDataWithShiftToList(output, (int)MathF.Round(alpha + 1e-3f), alphaMultiplierBits, ref buff, ref pos);
        }

        // Добавляем оставшиеся биты
        if (pos > 0)
            output.Add((byte)(buff & 0xFF));

        int bitCount =
            4 * luminanceBits +
            PatternBits +
            colorCount * (2 * colorBits + alphaBits) +
            4 * alphaMultiplierBits;

        return new EncodedBlockData(
            output.ToArray(),
            bitCount);
    }

    private static void WriteBlockData(
        BinaryWriter writer,
        EncodedBlockData blockData,
        ref long buff,
        ref int pos)
    {
        int bitsRemaining = blockData.BitCount;

        for (int byteIndex = 0;
             byteIndex < blockData.Bytes.Length && bitsRemaining > 0;
             byteIndex++)
        {
            int bitsToWrite =
                int.Min(8, bitsRemaining);

            long value =
                blockData.Bytes[byteIndex] &
                ((1L << bitsToWrite) - 1);

            buff |= value << pos;
            pos += bitsToWrite;
            bitsRemaining -= bitsToWrite;

            while (pos >= 8)
            {
                writer.Write((byte)(buff & 0xFF));
                buff >>>= 8;
                pos -= 8;
            }
        }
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
        uint width = reader.ReadUInt32();
        uint height = reader.ReadUInt32();
        var data = new byte[4 * width * height];
        
        float lMulInv = 1f / ((1 << luminanceBits) - 1);
        float cMulInv = 1f / ((1 << colorBits) - 1);
        float aMulInv = 1f / ((1 << alphaBits) - 1);
        int amMul = (1 << alphaMultiplierBits) - 1;
        float amFactor = amMul / 3f;
        
        int pos = 0;
        long buff = 0;
        
        Span<float> lightness = stackalloc float[4];
        Span<float> colors = stackalloc float[9]; // 3 цвета × 3 компоненты
        
        for (int by = 0; by < height; by += 2)
        for (int bx = 0; bx < width; bx += 2)
        {
            // Читаем яркости
            for (int y = 0; y < 2; y++)
            for (int x = 0; x < 2; x++)
                lightness[x + y * 2] = ReadDataOfSize(reader, luminanceBits, ref buff, ref pos) * lMulInv;
            
            // Читаем индекс паттерна
            int patternIndex = (int)ReadDataOfSize(reader, PatternBits, ref buff, ref pos);
            if ((uint)patternIndex >= (uint)CachedPatterns.Length)
            {
                throw new FormatException(
                    $"Invalid pattern index: {patternIndex}.");
            }
            var (pattern, colorCount) = CachedPatterns[patternIndex];
            
            // Читаем цвета
            for (int i = 0; i < colorCount; i++)
            {
                int colorIdx = i * 3;
                colors[colorIdx] = ReadDataOfSize(reader, colorBits, ref buff, ref pos) * cMulInv;
                colors[colorIdx + 1] = ReadDataOfSize(reader, colorBits, ref buff, ref pos) * cMulInv;
                colors[colorIdx + 2] = ReadDataOfSize(reader, alphaBits, ref buff, ref pos) * aMulInv;
            }
            
            // Декодируем пиксели
            for (int y = 0; y < 2; y++)
            for (int x = 0; x < 2; x++)
            {
                if (bx + x >= width || by + y >= height) 
                {
                    ReadDataOfSize(reader, alphaMultiplierBits, ref buff, ref pos);
                    continue;
                }
                
                float am = ReadDataOfSize(reader, alphaMultiplierBits, ref buff, ref pos) / amFactor;
                float mul = 2f * am / 3f;

                int colorIdx = pattern[x, y] * 3;
                float l = lightness[x + y * 2];
                float u = (colors[colorIdx] * 2 - 1) * 0.9278f;
                float v = (colors[colorIdx + 1] * 2 - 1) * 0.7874f;
                float t = MathUtils.Clamp(colors[colorIdx + 2] * mul, 0f, 1f);

                int i = (bx + x + (by + y) * (int)width) * 4;
    
                float r = MathUtils.Clamp(l + v, 0f, 1f);
                float g = MathUtils.Clamp(l - (0.2126f * v + 0.0722f * u) / 0.7152f, 0f, 1f);
                float b = MathUtils.Clamp(l + u, 0f, 1f);
                
                data[i] = (byte)(r * 255);
                data[i + 1] = (byte)(g * 255);
                data[i + 2] = (byte)(b * 255);
                data[i + 3] = (byte)(t * 255);
            }
        }

        return new RawImage(width, height, data);
    }

    /// <summary>
    /// Выбирает лучший паттерн для блока пикселей (оптимизированная версия)
    /// </summary>
    private static int SelectBestPattern(Span<float> block)
    {
        int bestIndex = 0;
        float minError = float.MaxValue;
        
        Span<float> variants = stackalloc float[15]; // 3 цвета × 5 компонент
        
        int patternCount = Patterns.GetLength(0);
        for (int i = 0; i < patternCount; i++)
        {
            variants.Clear();
            
            // Суммируем по группам
            for (int pixelIdx = 0; pixelIdx < 4; pixelIdx++)
            {
                int pos = Patterns[i, pixelIdx];
                int blockOffset = pixelIdx * 4;
                int varBase = pos * 5;
                
                float l = block[blockOffset];
                float u = block[blockOffset + 1];
                float v = block[blockOffset + 2];
                float a = block[blockOffset + 3];
                
                variants[varBase] += l * a;
                variants[varBase + 1] += u * a;
                variants[varBase + 2] += v * a;
                variants[varBase + 3] += a * a;
                variants[varBase + 4] += a;
            }
            
            // Нормализация
            for (int j = 0; j < 3; j++)
            {
                int vBase = j * 5;
                float weight = variants[vBase + 4];
                if (weight > 0)
                {
                    float invWeight = 1f / weight;
                    variants[vBase] *= invWeight;
                    variants[vBase + 1] *= invWeight;
                    variants[vBase + 2] *= invWeight;
                    variants[vBase + 3] *= invWeight;
                }
            }
            
            // Вычисление ошибки
            float error = 0f, div = 0f;
            for (int pixelIdx = 0; pixelIdx < 4; pixelIdx++)
            {
                int pos = Patterns[i, pixelIdx];
                int blockOffset = pixelIdx * 4;
                int varBase = pos * 5;
                
                float dl = variants[varBase] - block[blockOffset];
                float du = variants[varBase + 1] - block[blockOffset + 1];
                float dv = variants[varBase + 2] - block[blockOffset + 2];
                float da = variants[varBase + 3] - block[blockOffset + 3];
                float a = block[blockOffset + 3];
                
                error += (dl * dl + du * du + dv * dv + da * da) * a;
                div += a;
            }
            
            if (div > 0) 
                error /= div;
            
            if (error < minError)
            {
                minError = error;
                bestIndex = i;
            }
        }
        
        return bestIndex;
    }

    /// <summary>
    /// Записывает данные сдвинутыми битами в список
    /// </summary>
    private static void WriteDataWithShiftToList(List<byte> output, 
        long value, int shift, ref long buff, ref int pos)
    {
        buff |= value << pos;
        pos += shift;
        while (pos >= 8)
        {
            output.Add((byte)(buff & 0xFF));
            buff >>>= 8;
            pos -= 8;
        }
    }

    /// <summary>
    /// Читает данные заданного размера из потока
    /// </summary>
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
    }
}
