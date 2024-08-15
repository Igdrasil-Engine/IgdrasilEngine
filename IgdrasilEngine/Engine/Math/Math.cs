namespace IgdrasilEngine.Engine.Math;

public static class Math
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
}