using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

/// <summary>
/// Структура для описания начала чтения/записи изображения
/// </summary>
public readonly struct ImageOrigin
{
    /// <summary>
    /// Координата X
    /// </summary>
    public readonly nuint X;
    
    /// <summary>
    /// Координата Y
    /// </summary>
    public readonly nuint Y;
    
    /// <summary>
    /// Координата Z
    /// </summary>
    public readonly nuint Z;

    public ImageOrigin(nuint x = 0, nuint y = 0, nuint z = 0)
    {
        X = x;
        Y = y;
        Z = z;
    }

    /// <summary>
    /// Конвертирует в массив для OpenCL API
    /// </summary>
    public nuint[] ToArray() => [X, Y, Z];

    public static ImageOrigin Zero => new(0, 0, 0);
}

/// <summary>
/// Структура для описания размера области в изображении
/// </summary>
public readonly struct ImageRegion
{
    /// <summary>
    /// Ширина области
    /// </summary>
    public readonly nuint Width;
    
    /// <summary>
    /// Высота области
    /// </summary>
    public readonly nuint Height;
    
    /// <summary>
    /// Глубина области (для 3D изображений)
    /// </summary>
    public readonly nuint Depth;

    public ImageRegion(nuint width, nuint height = 1, nuint depth = 1)
    {
        Width = width;
        Height = height;
        Depth = depth;
    }

    /// <summary>
    /// Конвертирует в массив для OpenCL API
    /// </summary>
    public nuint[] ToArray() => [Width, Height, Depth];
}

/// <summary>
/// Типизированный помощник для 2D изображений
/// </summary>
public static class Image2D
{
    /// <summary>
    /// Создаёт формат RGBA для float элементов
    /// </summary>
    public static ImageFormat CreateRGBAFloat() => new(ChannelOrder.Rgba, ChannelType.Float);

    /// <summary>
    /// Создаёт формат RGBA для byte элементов
    /// </summary>
    public static ImageFormat CreateRGBAByte() => new(ChannelOrder.Rgba, ChannelType.UnormInt8);

    /// <summary>
    /// Создаёт формат BGRA для byte элементов
    /// </summary>
    public static ImageFormat CreateBGRAByte() => new(ChannelOrder.Bgra, ChannelType.UnormInt8);

    /// <summary>
    /// Создаёт описание 2D изображения
    /// </summary>
    public static ImageDesc CreateDesc(nuint width, nuint height)
        => new(MemObjectType.Image2D, width, height, 0, 0, 0, 0, 0, 0);
}

/// <summary>
/// Типизированный помощник для 3D изображений
/// </summary>
public static class Image3D
{
    /// <summary>
    /// Создаёт формат RGBA для float элементов
    /// </summary>
    public static ImageFormat CreateRGBAFloat() => new(ChannelOrder.Rgba, ChannelType.Float);

    /// <summary>
    /// Создаёт описание 3D изображения
    /// </summary>
    public static ImageDesc CreateDesc(nuint width, nuint height, nuint depth)
        => new(MemObjectType.Image3D, width, height, depth, 0, 0, 0, 0, 0);
}
