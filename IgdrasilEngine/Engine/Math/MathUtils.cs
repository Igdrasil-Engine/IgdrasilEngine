using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math;

public static class MathUtils
{
    public static float Lerp(float a, float b, float t)
    {
        return a + (b - a) * t;
    }
    public static float InverseLerp(float a, float b, float x)
    {
        var dst = b - a;
        if (dst == 0) return 0;
        return (x - a) / dst;
    }
    public static float Clamp(this float value, float min, float max)
    {
        return MathF.Min(max, MathF.Max(min, value));
    }

    public static Vector2 Reflect(this Vector2 vector, Vector2 normal)
    {
        var normalLength = 2 * Vector2.Dot(normal, vector) / normal.LengthSquared;
        return vector - normal * normalLength;
    }
    public static Vector3 Reflect(this Vector3 vector, Vector3 normal)
    {
        var normalLength = 2 * Vector3.Dot(normal, vector) / normal.LengthSquared;
        return vector - normal * normalLength;
    }
}