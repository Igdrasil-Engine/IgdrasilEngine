using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Mathematics.Operators.Gradient;

public class Gradient2D(float delta) : IOperator<FVector2, float, FVector2>
{
    public FVector2 Apply(FVector2 position, Func<FVector2, float> selector) {
        var dx = new FVector2(delta, 0);
        var dy = new FVector2(0, delta);
        return new FVector2(
            selector(position + dx) - selector(position - dx),
            selector(position + dy) - selector(position - dy)
        ) / (2 * delta);
    }
}