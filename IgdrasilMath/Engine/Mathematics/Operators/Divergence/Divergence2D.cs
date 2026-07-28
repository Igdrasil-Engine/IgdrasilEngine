using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Mathematics.Operators.Divergence;

public class Divergence2D(float delta) : IOperator<FVector2, FVector2, float>
{
    public float Apply(FVector2 position, Func<FVector2, FVector2> selector) {
        var dx = new FVector2(delta, 0);
        var dy = new FVector2(0, delta);
        return (
            selector(position + dx).X - selector(position - dx).X
            + selector(position + dy).Y - selector(position - dy).Y
         ) / (2 * delta);
    }
}