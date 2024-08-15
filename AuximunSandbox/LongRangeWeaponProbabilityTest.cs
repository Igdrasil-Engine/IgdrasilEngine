namespace AuximunSandbox;

public static class LongRangeWeaponProbabilityTest
{
    public const float Angle = 10f;
    public const float TargetRadius = 0.75f;
    public const float TargetHeight = 2;
    public const float HalfHeight = TargetHeight * 0.5f;

    public static void ProbabilityTest()
    {
        float limit = 1000;
        float prev = 0;
        for (var dst = 0f; dst < limit; dst += 0.1f)
        {
            var p = Probability(dst);
            if (Math.Abs(p - prev) < 0.05) continue;
            Console.WriteLine($"Dst: {dst:f} P: {p * 100:f} %");
            prev = p;
        }
        Console.WriteLine($"Dst: >{limit} P: {prev * 100:f} %");
    }
    public static float Dispersion(float distance)
    {
        return 0.5f * distance * MathF.Tan(MathF.PI * Angle / 180);
    }
 
    public static float Distribution(float distance, float x)
    {
        var div = MathF.Sqrt(2) * MathF.Abs(Dispersion(distance));
        return 0.5f * (1 + MathF.Tanh(1.2f * x / div));
    }
    public static float Probability(float distance)
    {
        var pv = Distribution(distance, HalfHeight) -Distribution(distance, -HalfHeight);
        var ph = Distribution(distance, TargetRadius) -Distribution(distance, -TargetRadius);
        return pv + ph - pv * ph;
    }
}