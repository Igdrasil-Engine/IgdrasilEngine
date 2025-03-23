using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Math.Distributions;

public class NormalDistribution : IDistribution
{
    [SerializableField, ShowInInspector] public float Mean { get; }
    [SerializableField, ShowInInspector] public float StandardDeviation { get; }
    private readonly float _dispersion2;
    private readonly float _const;
    private const float ApproxConst = 1.1785113f;

    private NormalDistribution()
    {
        _dispersion2 = 2 * StandardDeviation * StandardDeviation;
        _const = 1f / MathF.Sqrt(MathF.PI * _dispersion2);
    }
    public NormalDistribution(float mean, float standardDeviation)
    {
        Mean = mean;
        StandardDeviation = standardDeviation;
        _dispersion2 = 2 * standardDeviation * standardDeviation;
        _const = 1f / MathF.Sqrt(MathF.PI * _dispersion2);
    }

    public float Compute(float x)
    {
        var sx = x - Mean;
        return _const * MathF.Exp(-(sx * sx) / _dispersion2);
    }

    public float RandomValue(Random random)
    {
        return Approx(random.NextFloat());
    }

    private float Approx(float y)
    {
        return StandardDeviation * ApproxConst * MathF.Atanh(2 * y - 1) + Mean;
    }
}