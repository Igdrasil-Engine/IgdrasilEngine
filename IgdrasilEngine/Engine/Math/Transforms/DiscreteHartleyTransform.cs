namespace IgdrasilEngine.Engine.Math.Transforms;

public class DiscreteHartleyTransform : ITransform<float[], float[]>
{
    private static readonly float Sqrt2 = MathF.Sqrt(2);
    private const float Pi4 = 0.25f * MathF.PI;

    public float[] Transform(float[] input)
    {
        var output = new float[input.Length];
        for (var i = 0; i < input.Length; i++)
            output[i] = Hartley(i, input) / input.Length;
        return output;
    }

    public float[] Inverse(float[] input)
    {
        var output = new float[input.Length];
        for (var i = 0; i < input.Length; i++)
            output[i] = Hartley(i, input);
        return output;
    }
    

    private static float Hartley(float frequency, float[] data)
    {
        var factor = MathF.Tau * frequency / data.Length;
        var output = 0f;
        for (var i = 0; i < data.Length; i++)
        {
            var pos = i * factor;
            output += data[i] * MathF.Sin(pos + Pi4);
        }
        return Sqrt2 * output;
    }
}