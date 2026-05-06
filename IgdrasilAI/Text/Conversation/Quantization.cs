namespace IgdrasilEngine.Engine.AI.Text.Conversation;

/// <summary>
/// Опции квантизации модели.
/// </summary>
public record ModelQuantization(
    QuantizationType QuantizationType,
    int BitsPerWeight = 8,
    bool UseGPU = true)
{
    /// <summary>
    /// Квантизация 4-bit (минимальный размер, хорошая скорость).
    /// </summary>
    public static ModelQuantization Int4 => new(QuantizationType.Int4, 4);

    /// <summary>
    /// Квантизация 8-bit (баланс размера и качества).
    /// </summary>
    public static ModelQuantization Int8 => new(QuantizationType.Int8, 8);

    /// <summary>
    /// Float16 (высокое качество, больший размер).
    /// </summary>
    public static ModelQuantization Float16 => new(QuantizationType.Float16, 16);

    /// <summary>
    /// Без квантизации (полная точность).
    /// </summary>
    public static ModelQuantization None => new(QuantizationType.None, 32);
}

/// <summary>
/// Тип квантизации модели.
/// </summary>
public enum QuantizationType
{
    None,
    Int4,
    Int8,
    Float16
}