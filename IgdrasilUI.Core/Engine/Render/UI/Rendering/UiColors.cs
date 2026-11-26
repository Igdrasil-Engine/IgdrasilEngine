using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Render.UI.Rendering;

/// <summary>Backend-neutral colors used by UI style parsing and command generation.</summary>
internal static class UiColors
{
    public static readonly FVector4 Transparent = new(0, 0, 0, 0);
    public static readonly FVector4 White = new(1, 1, 1, 1);
    public static readonly FVector4 Black = new(0, 0, 0, 1);
    public static readonly FVector4 Red = new(1, 0, 0, 1);
    public static readonly FVector4 Green = new(0, 1, 0, 1);
    public static readonly FVector4 Blue = new(0, 0, 1, 1);
    public static readonly FVector4 Gray = new(.5f, .5f, .5f, 1);
    public static readonly FVector4 Yellow = new(1, 1, 0, 1);
    public static readonly FVector4 Cyan = new(0, 1, 1, 1);
    public static readonly FVector4 Magenta = new(1, 0, 1, 1);
}
