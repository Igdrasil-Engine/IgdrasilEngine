using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Math.Distributions;

public class NormalDistribution : IDistribution
{
    [SerializableField, ShowInInspector] public float Mean { get; }
    [SerializableField, ShowInInspector] public float StandardDeviation { get; } = 1;
    private readonly float _const;
    private readonly float _inv;
    private const float ApproxConst = 1.1785113f;

    private NormalDistribution()
    {
        _inv = StandardDeviation * MathF.Sqrt(MathF.PI);
        _const = 1f / _inv;
    }
    public NormalDistribution(float mean, float standardDeviation)
    {
        Mean = mean;
        StandardDeviation = standardDeviation;
        _inv = StandardDeviation * MathF.Sqrt(MathF.PI);
        _const = 1f / _inv;
    }

    public float Compute(float x)
    {
        var sx = (x - Mean) / StandardDeviation;
        return _const * MathF.Exp(-sx * sx);
    }

    public float RandomValue(Random random)
    {
        return Exact(random.NextFloat(), random.NextBool());
    }

    private float Approx(float y)
    {
        return StandardDeviation * ApproxConst * MathF.Atanh(2 * y - 1) + Mean;
    }
    private float Exact(float y, bool negative)
    {
        var value = StandardDeviation * MathF.Sqrt(-MathF.Log(y * _inv));
        return (negative ? -value : value) - Mean;
    }
}