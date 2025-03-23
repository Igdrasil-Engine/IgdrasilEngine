using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.Math.Distributions;

public interface IDistribution
{
    public float Compute(float x);
    public float RandomValue(Random random);
}