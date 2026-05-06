using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.Math.Vectors;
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
    [SerializableField] public uint Width { get; private set; }
    /// <summary>
    /// Высота изображения в пикселях
    /// </summary>
    [SerializableField] public uint Height { get; private set;  }
    /// <summary>
    /// Данные изображения в формате RGBA
    /// </summary>
    [SerializableField] public byte[] Data { get; private set;  }
    /// <summary>
    /// Параметры текстуры
    /// </summary>
    [SerializableField] public List<Parameter> Parameters { get; private set; }
    /// <summary>
    /// Создает пустое изображение
    /// </summary>
    public RawImage() { }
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
        var image = ImageResult.FromStream(stream, StbImageSharp.ColorComponents.RedGreenBlueAlpha)
            ?? throw new IOException("Failed to load image!");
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
        writer.WriteBmp(Data, (int) Width, (int) Height, ColorComponents.RedGreenBlueAlpha, stream);
    }
    /// <summary>
    /// Сохраняет изображение в поток в формате PNG
    /// </summary>
    /// <param name="stream">Поток, в который сохраняется изображение</param>
    public readonly void SavePng(Stream stream)
    {
        var writer = new ImageWriter();
        writer.WritePng(Data, (int) Width, (int) Height, ColorComponents.RedGreenBlueAlpha, stream);
    }
    /// <summary>
    /// Сохраняет изображение в поток в формате JPG с заданным качеством
    /// </summary>
    /// <param name="stream">Поток, в который сохраняется изображение</param>
    /// <param name="quality">Качество изображения</param>
    public readonly void SaveJpg(Stream stream, int quality)
    {
        var writer = new ImageWriter();
        writer.WriteJpg(Data, (int) Width, (int) Height, ColorComponents.RedGreenBlueAlpha, stream, quality);
    }
    /// <summary>
    /// Сохраняет изображение в поток в формате HDR
    /// </summary>
    /// <param name="stream">Поток, в который сохраняется изображение</param>
    public readonly void SaveHdr(Stream stream)
    {
        var writer = new ImageWriter();
        writer.WriteHdr(Data, (int) Width, (int) Height, ColorComponents.RedGreenBlueAlpha, stream);
    }
    /// <summary>
    /// Сохраняет изображение в поток в формате TGA
    /// </summary>
    /// <param name="stream">Поток, в который сохраняется изображение</param>
    public readonly void SaveTga(Stream stream)
    {
        var writer = new ImageWriter();
        writer.WriteTga(Data, (int) Width, (int) Height, ColorComponents.RedGreenBlueAlpha, stream);
    }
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
        [SerializableField] public TextureParameterName Name { get; private set; }
        /// <summary>
        /// Значение параметра текстуры
        /// </summary>
        [SerializableField] public int Value { get; private set; }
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
