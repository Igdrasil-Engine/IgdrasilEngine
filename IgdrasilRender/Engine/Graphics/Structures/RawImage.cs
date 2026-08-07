using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.IO.Codecs.Image;
using IgdrasilEngine.Engine.Mathematics;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Utils.Compression;
using Silk.NET.OpenGL;
using StbImageSharp;
using StbImageWriteSharp;
using ColorComponents = StbImageWriteSharp.ColorComponents;

namespace IgdrasilEngine.Engine.Graphics.Structures;

/// <summary>
/// Структура для хранения необработанного изображения
/// </summary>
[Serializable]
public struct RawImage
{
    /// <summary>
    /// Ширина изображения в пикселях
    /// </summary>
    [SerializableField]
    public uint Width { get; private set; }

    /// <summary>
    /// Высота изображения в пикселях
    /// </summary>
    [SerializableField]
    public uint Height { get; private set; }

    /// <summary>
    /// Данные изображения в формате RGBA
    /// </summary>
    [SerializableField]
    public byte[] Data { get; private set; }

    /// <summary>
    /// Параметры текстуры
    /// </summary>
    [SerializableField]
    public List<Parameter> Parameters { get; private set; }

    /// <summary>
    /// Создает пустое изображение
    /// </summary>
    public RawImage()
    {
    }

    /// <summary>
    /// Создает изображение с заданными параметрами
    /// </summary>
    /// <param name="width">Ширина изображения в пикселях</param>
    /// <param name="height">Высота изображения в пикселях</param>
    /// <param name="data">Данные изображения в формате RGBA</param>
    public RawImage(uint width, uint height, byte[] data)
    {
        Parameters = [];
        Width = width;
        Height = height;
        Data = data;
    }

    /// <summary>
    /// Создает пустое изображение с заданными размерами
    /// </summary>
    /// <param name="width">Ширина изображения в пикселях</param>
    /// <param name="height">Высота изображения в пикселях</param>
    public RawImage(uint width, uint height)
    {
        Parameters = [];
        Width = width;
        Height = height;
        Data = new byte[width * height * 4];
    }

    /// <summary>
    /// Создает изображение, загруженное из потока
    /// </summary>
    /// <param name="stream">Поток, из которого загружается изображение</param>
    /// <exception cref="IOException">Если не удалось загрузить изображение</exception>
    public RawImage(Stream stream)
    {
        
        var image = ImageResult.FromStream(stream, StbImageSharp.ColorComponents.RedGreenBlueAlpha);
        Parameters = [];
        Width = (uint)image.Width;
        Height = (uint)image.Height;
        Data = image.Data;
    }

    /// <summary>
    /// Allows drawing a pixel at the specified position with the given color.
    /// </summary>
    /// <param name="x">The horizontal position of the pixel.</param>
    /// <param name="y">The vertical position of the pixel.</param>
    /// <param name="color">The color of the pixel, represented as an FVector4.</param>
    public void DrawPixel(int x, int y, FVector4 color)
    {
        var pos = (x + y * (int)Width) * 4;
        Data[pos + 0] = (byte)(color.X.Clamp(0, 1) * 255);
        Data[pos + 1] = (byte)(color.Y.Clamp(0, 1) * 255);
        Data[pos + 2] = (byte)(color.Z.Clamp(0, 1) * 255);
        Data[pos + 3] = (byte)(color.W.Clamp(0, 1) * 255);
    }

    /// <summary>
    /// Retrieves the color of a pixel at the specified coordinates.
    /// </summary>
    /// <param name="x">The x-coordinate of the pixel.</param>
    /// <param name="y">The y-coordinate of the pixel.</param>
    /// <returns>A vector representing the RGBA color of the pixel, where each component is normalized between 0 and 1.</returns>
    public FVector4 GetPixel(int x, int y)
    {
        var pos = (x + y * (int)Width) * 4;
        return new FVector4(Data[pos + 0] / 255f, Data[pos + 1] / 255f, Data[pos + 2] / 255f, Data[pos + 3] / 255f);
    }

    /// <summary>
    /// Сохраняет изображение в поток в формате BMP
    /// </summary>
    /// <param name="stream">Поток, в который сохраняется изображение</param>
    public readonly void SaveBmp(Stream stream)
    {
        var writer = new ImageWriter();
        writer.WriteBmp(Data, (int)Width, (int)Height, ColorComponents.RedGreenBlueAlpha, stream);
    }

    /// <summary>
    /// Сохраняет изображение в поток в формате PNG
    /// </summary>
    /// <param name="stream">Поток, в который сохраняется изображение</param>
    public readonly void SavePng(Stream stream)
    {
        var writer = new ImageWriter();
        writer.WritePng(Data, (int)Width, (int)Height, ColorComponents.RedGreenBlueAlpha, stream);
    }

    /// <summary>
    /// Сохраняет изображение в поток в формате JPG с заданным качеством
    /// </summary>
    /// <param name="stream">Поток, в который сохраняется изображение</param>
    /// <param name="quality">Качество изображения</param>
    public readonly void SaveJpg(Stream stream, int quality)
    {
        var writer = new ImageWriter();
        writer.WriteJpg(Data, (int)Width, (int)Height, ColorComponents.RedGreenBlueAlpha, stream, quality);
    }

    /// <summary>
    /// Сохраняет изображение в поток в формате HDR
    /// </summary>
    /// <param name="stream">Поток, в который сохраняется изображение</param>
    public readonly void SaveHdr(Stream stream)
    {
        var writer = new ImageWriter();
        writer.WriteHdr(Data, (int)Width, (int)Height, ColorComponents.RedGreenBlueAlpha, stream);
    }

    /// <summary>
    /// Сохраняет изображение в поток в формате TGA
    /// </summary>
    /// <param name="stream">Поток, в который сохраняется изображение</param>
    public readonly void SaveTga(Stream stream)
    {
        var writer = new ImageWriter();
        writer.WriteTga(Data, (int)Width, (int)Height, ColorComponents.RedGreenBlueAlpha, stream);
    }

    /// <summary>
    /// Сохраняет изображение в формате Nic (Nighthogg Image Codec).
    /// </summary>
    /// <param name="stream">Поток, в который будет сохранено изображение.</param>
    /// <param name="colorBits">Количество битов для хранения цвета. Значение по умолчанию: 6.</param>
    /// <param name="luminanceBits">Количество битов для хранения яркости. Значение по умолчанию: 8.</param>
    /// <param name="alphaBits">Количество битов для хранения альфа-канала. Значение по умолчанию: 4.</param>
    /// <param name="alphaMultiplierBits">Количество битов для хранения множителя альфа-канала. Значение по умолчанию: 2.</param>
    /// <param name="compressionMethod">Метод сжатия данных. Значение по умолчанию: CompressionMethod.Deflate.</param>
    /// <param name="useParallel">Указывает, использовать ли многопоточность при сохранении изображения. Значение по умолчанию: true</param>
    public readonly void SaveNic(Stream stream,
        byte colorBits = 6, byte luminanceBits = 8,
        byte alphaBits = 4, byte alphaMultiplierBits = 2,
        CompressionMethod compressionMethod = CompressionMethod.Deflate,
        bool useParallel = true) => stream.Write(NighthoggImageCodecOptimized.Encode(
        this,
        colorBits,
        luminanceBits,
        alphaBits,
        alphaMultiplierBits,
        compressionMethod,
        useParallel
    ));

    /// <summary>
    /// Сохраняет изображение в формате MLC (Moonlight Compressed Image).
    /// </summary>
    /// <param name="stream">Поток, в который будет записан результат.</param>
    /// <param name="colorBits">Количество бит на цветовой канал.</param>
    /// <param name="luminanceBits">Количество бит на канал яркости.</param>
    /// <param name="alphaBits">Количество бит на альфа-канал.</param>
    /// <param name="compressionMethod">Метод сжатия данных.</param>
    /// <param name="iterations">Количество итераций для алгоритма сжатия.</param>
    /// <param name="learningRate">Скорость обучения для алгоритма сжатия.</param>
    public readonly void SaveMlc(Stream stream,
        byte colorBits = 6, byte luminanceBits = 8, byte alphaBits = 2,
        CompressionMethod compressionMethod = CompressionMethod.Deflate,
        int iterations = 16, float learningRate = 0.025f) =>
        stream.Write(MoonlightImageCodec.Encode(
            this,
            colorBits,
            luminanceBits,
            alphaBits,
            compressionMethod,
            iterations,
            learningRate
        ));

    /// <summary>
    /// Количество цветовых каналов
    /// </summary>
    public readonly int ColorBits => (int)(Data.Length / (Width * Height));

    /// <summary>
    /// Параметр текстуры
    /// </summary>
    [Serializable]
    public class Parameter
    {
        /// <summary>
        /// Имя параметра текстуры
        /// </summary>
        [SerializableField]
        public TextureParameterName Name { get; private set; }

        /// <summary>
        /// Значение параметра текстуры
        /// </summary>
        [SerializableField]
        public int Value { get; private set; }

        /// <summary>
        /// Создает параметр текстуры с заданным именем и значением
        /// </summary>
        /// <param name="name">Имя параметра текстуры</param>
        /// <param name="value">Значение параметра текстуры</param>
        public Parameter(TextureParameterName name, int value)
        {
            Name = name;
            Value = value;
        }
    }
}
