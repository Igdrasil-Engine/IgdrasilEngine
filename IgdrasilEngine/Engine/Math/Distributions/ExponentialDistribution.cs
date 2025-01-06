using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Math.Distributions;

public class ExponentialDistribution : IDistribution
{
    [SerializableField, ShowInInspector] private float Alpha { get; }
    public ExponentialDistribution(float alpha)
    {
        Alpha = alpha;
    }

    public float Compute(float x)
    {
        return Alpha * MathF.Exp(-Alpha * x);
    }

    public float RandomValue(Random random)
    {
        return -MathF.Log(1 - random.NextFloat()) / Alpha;
    }
}