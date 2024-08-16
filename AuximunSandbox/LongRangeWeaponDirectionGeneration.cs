using IgdrasilEngine.Engine.Math.Curves.Bezier;
using IgdrasilEngine.Engine.Math.Vectors;
using Math = IgdrasilEngine.Engine.Math.Math;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace AuximunSandbox;

public class LongRangeWeaponDirectionGeneration
{
    public const float Angle = 10f;
    public static AnimationCurve Curve = new(new []
    {
        new AnimationCurve.Point(Vector2.Up, 0, 0.5f, 0),
        new AnimationCurve.Point(Vector2.One * 0.5f, MathF.PI / 6, 0.5f, 0.5f),
        new AnimationCurve.Point(Vector2.Right, 0, 0, 1f)
    });

    public static void Main()
    {
        const int bucketCount = 100;
        const int testCount = 100000;
        var random = new Random();
        var count = new float[bucketCount];
        for (var i = 0; i < testCount; i++)
            count[(int)(random.NextFloatByCurve(Curve) * bucketCount)]++;

        for (var i = 0; i < bucketCount; i++)
        {
            var x = (float) i / bucketCount;
            Console.WriteLine($"X: {x:f} Pc: {10 * count[i] / testCount:f} Pr: {Curve.Compute(x):f}");
        }
    }
}