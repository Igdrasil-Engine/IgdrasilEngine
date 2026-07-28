using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Mathematics.Operators.Gradient;

public class Gradient3D(float delta) : IOperator<FVector3, float, FVector3>
{
    public FVector3 Apply(FVector3 position, Func<FVector3, float> selector) {
        var dx = new FVector3(delta, 0, 0);
        var dy = new FVector3(0, delta, 0);
        var dz = new FVector3(0, 0, delta);
        return new FVector3(
            selector(position + dx) - selector(position - dx),
            selector(position + dy) - selector(position - dy),
            selector(position + dz) - selector(position - dz)
        ) / (2 * delta);
    }
}