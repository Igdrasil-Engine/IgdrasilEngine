namespace IgdrasilEngine.Engine.Math;

public static class Math
{
    public static float Lerp(float a, float b, float t)
    {
        return a + (b - a) * t;
    }
}