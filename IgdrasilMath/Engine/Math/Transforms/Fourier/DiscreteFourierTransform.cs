using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Transforms.Fourier;

public class DiscreteFourierTransform : ITransform<Vector2[], Vector2[]>
{
    public Vector2[] Transform(Vector2[] input)
    {
        var output = new Vector2[input.Length];
        for (var i = 0; i < input.Length; i++)
            output[i] = FwdFreq(i, input);
        return output;
    }

    public Vector2[] Inverse(Vector2[] input)
    {
        var output = new Vector2[input.Length];
        for (var i = 0; i < input.Length; i++)
            output[i] = BwdFreq(i, input);
        return output;
    }
    

    
    private static Vector2 FwdFreq(float frequency, Vector2[] data)
    {
        var factor = MathF.Tau * frequency / data.Length;
        var output = Vector2.Zero;
        for (var i = 0; i < data.Length; i++)
        {
            var pos = i * factor;
            var vec = new Vector2(MathF.Cos(pos), -MathF.Sin(pos));
            output += new Vector2(
                data[i].X * vec.X - data[i].Y * vec.Y,
                data[i].X * vec.Y + data[i].Y * vec.X
            );
        }
        return output / data.Length;
    }

    private static Vector2 BwdFreq(float frequency, Vector2[] data)
    {
        var factor = MathF.Tau * frequency / data.Length;
        var output = Vector2.Zero;
        for (var i = 0; i < data.Length; i++)
        {
            var pos = i * factor;
            var vec = new Vector2(MathF.Cos(pos), MathF.Sin(pos));
            output += new Vector2(
                data[i].X * vec.X - data[i].Y * vec.Y,
                data[i].X * vec.Y + data[i].Y * vec.X
            );
        }
        return output;
    }
}