using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Render;

/// <summary>
/// Статический класс с предопределенными цветами
/// </summary>
public static class Colors
{
    /// <summary>
    /// Красный цвет
    /// </summary>
    public static FVector4 Red => new(1f, 0f, 0f, 1f);
    /// <summary>
    /// Зеленый цвет
    /// </summary>
    public static FVector4 Green => new(0f, 1f, 0f, 1f);
    /// <summary>
    /// Синий цвет
    /// </summary>
    public static FVector4 Blue => new(0f, 0f, 1f, 1f);
    /// <summary>
    /// Белый цвет
    /// </summary>
    public static FVector4 White => new(1f, 1f, 1f, 1f);
    /// <summary>
    /// Черный цвет
    /// </summary>
    public static FVector4 Black => new(0f, 0f, 0f, 1f);
    /// <summary>
    /// Серый цвет
    /// </summary>
    public static FVector4 Gray => new(0.5f, 0.5f, 0.5f, 1f);
    /// <summary>
    /// Желтый цвет
    /// </summary>
    public static FVector4 Yellow => new(1f, 1f, 0f, 1f);
    /// <summary>
    /// Циановый цвет
    /// </summary>
    public static FVector4 Cyan => new(0f, 1f, 1f, 1f);
    /// <summary>
    /// Магента цвет
    /// </summary>
    public static FVector4 Magenta => new(1f, 0f, 1f, 1f);
    /// <summary>
    /// Прозрачный цвет
    /// </summary>
    public static FVector4 Transparent => new(0f, 0f, 0f, 0f);
}