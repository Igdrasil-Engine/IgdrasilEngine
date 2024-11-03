using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Transforms.Fourier;

public class FastFourierTransformRadix2 : ITransform<Vector2[], Vector2[]>
{
    public Vector2[] Transform(Vector2[] input)
    {
        if (input.Length % 2 != 0 || input.Length <= 16)
        {
            var output = new Vector2[input.Length];
            for (var i = 0; i < input.Length; i++)
                output[i] = FwdFreq(i, input);
            return output;
        }
        else
        {
            var e = Transform(input.Where((_, i) => i % 2 == 0).ToArray());
            var o = Transform(input.Where((_, i) => i % 2 == 1).ToArray());
            var half = input.Length >>> 1;
            var factor = MathF.Tau / input.Length;

            var output = new Vector2[input.Length];
            for (var i = 0; i < half; i++)
            {
                var pos = factor * i;
                var vec = new Vector2(MathF.Cos(pos), -MathF.Sin(pos));
                var to = new Vector2(
                    o[i].X * vec.X - o[i].Y * vec.Y,
                    o[i].X * vec.Y + o[i].Y * vec.X
                );
                output[i] = (e[i] + to) / 2;
                output[i + half] = (e[i] - to) / 2;
            }

            return output;
        }
    }

    public Vector2[] Inverse(Vector2[] input)
    {
        if (input.Length % 2 != 0 || input.Length <= 16)
        {
            var output = new Vector2[input.Length];
            for (var i = 0; i < input.Length; i++)
                output[i] = BwdFreq(i, input);
            return output;
        }
        else
        {
            var e = Inverse(input.Where((_, i) => i % 2 == 0).ToArray());
            var o = Inverse(input.Where((_, i) => i % 2 == 1).ToArray());
            var half = input.Length >>> 1;
            var factor = MathF.Tau / input.Length;

            var output = new Vector2[input.Length];
            for (var i = 0; i < half; i++)
            {
                var x = factor * i;
                var vec = new Vector2(MathF.Cos(x), MathF.Sin(x));
                var to = new Vector2(
                    o[i].X * vec.X - o[i].Y * vec.Y,
                    o[i].X * vec.Y + o[i].Y * vec.X
                );
                output[i] = e[i] + to;
                output[i + half] = e[i] - to;
            }
            return output;
        }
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
            var x = i * factor;
            var vec = new Vector2(MathF.Cos(x), MathF.Sin(x));
            output += new Vector2(
                data[i].X * vec.X - data[i].Y * vec.Y,
                data[i].X * vec.Y + data[i].Y * vec.X
            );
        }
        return output;
    }
}