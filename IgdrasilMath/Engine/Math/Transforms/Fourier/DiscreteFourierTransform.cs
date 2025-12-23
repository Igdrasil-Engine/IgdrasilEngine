using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Math.Transforms.Fourier;

public class DiscreteFourierTransform : ITransform<FVector2[], FVector2[]>
{
    public FVector2[] Transform(FVector2[] input)
    {
        var output = new FVector2[input.Length];
        for (var i = 0; i < input.Length; i++)
            output[i] = FwdFreq(i, input);
        return output;
    }

    public FVector2[] Inverse(FVector2[] input)
    {
        var output = new FVector2[input.Length];
        for (var i = 0; i < input.Length; i++)
            output[i] = BwdFreq(i, input);
        return output;
    }
    

    
    private static FVector2 FwdFreq(float frequency, FVector2[] data)
    {
        var factor = MathF.Tau * frequency / data.Length;
        var output = FVector2.Zero;
        for (var i = 0; i < data.Length; i++)
        {
            var pos = i * factor;
            var vec = new FVector2(MathF.Cos(pos), -MathF.Sin(pos));
            output += new FVector2(
                data[i].X * vec.X - data[i].Y * vec.Y,
                data[i].X * vec.Y + data[i].Y * vec.X
            );
        }
        return output / data.Length;
    }

    private static FVector2 BwdFreq(float frequency, FVector2[] data)
    {
        var factor = MathF.Tau * frequency / data.Length;
        var output = FVector2.Zero;
        for (var i = 0; i < data.Length; i++)
        {
            var pos = i * factor;
            var vec = new FVector2(MathF.Cos(pos), MathF.Sin(pos));
            output += new FVector2(
                data[i].X * vec.X - data[i].Y * vec.Y,
                data[i].X * vec.Y + data[i].Y * vec.X
            );
        }
        return output;
    }
}