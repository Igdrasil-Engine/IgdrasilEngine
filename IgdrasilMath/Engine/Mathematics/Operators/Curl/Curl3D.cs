using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Mathematics.Operators.Curl;

public class Curl3D(float delta) : IOperator<FVector3, FVector3, FVector3>
{
    public FVector3 Apply(FVector3 position, Func<FVector3, FVector3> selector) {
        var dx = new FVector3(delta, 0, 0);
        var dy = new FVector3(0, delta, 0);
        var dz = new FVector3(0, 0, delta);
        return new FVector3(
            selector(position + dy).Z - selector(position - dy).Z
            + selector(position - dz).Y - selector(position + dz).Y,
            selector(position + dz).X - selector(position - dz).X
            + selector(position - dx).Z - selector(position + dx).Z,
            selector(position + dx).Y - selector(position - dx).Y
            + selector(position - dy).X - selector(position + dy).X
        ) / (2 * delta);
    }
}