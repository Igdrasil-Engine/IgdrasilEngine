using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Mathematics.Operators.Curl;

public class Curl2D(float delta) : IOperator<FVector2, FVector2, float>
{
    public float Apply(FVector2 position, Func<FVector2, FVector2> selector) {
        var dx = new FVector2(delta, 0);
        var dy = new FVector2(0, delta);
        return (
            selector(position + dx).Y - selector(position - dx).Y
            + selector(position - dy).X - selector(position + dy).X
        ) / (2 * delta);
    }
}