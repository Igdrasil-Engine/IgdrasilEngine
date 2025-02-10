using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Render;

public static class Colors
{
    public static Vector4 Red => new(1f, 0f, 0f, 1f);
    public static Vector4 Green => new(0f, 1f, 0f, 1f);
    public static Vector4 Blue => new(0f, 0f, 1f, 1f);
    public static Vector4 White => new(1f, 1f, 1f, 1f);
    public static Vector4 Black => new(0f, 0f, 0f, 1f);
    public static Vector4 Gray => new(0.5f, 0.5f, 0.5f, 1f);
    public static Vector4 Yellow => new(1f, 1f, 0f, 1f);
    public static Vector4 Cyan => new(0f, 1f, 1f, 1f);
    public static Vector4 Magenta => new(1f, 0f, 1f, 1f);
    public static Vector4 Transparent => new(0f, 0f, 0f, 0f);
}