using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Mathematics.Operators.Divergence;

public class Divergence3D(float delta) : IOperator<FVector3, FVector3, float>
{
    public float Apply(FVector3 position, Func<FVector3, FVector3> selector) {
        var dx = new FVector3(delta, 0, 0);
        var dy = new FVector3(0, delta, 0);
        var dz = new FVector3(0, 0, delta);
        return (
            selector(position + dx).X - selector(position - dx).X
            + selector(position + dy).Y - selector(position - dy).Y
            + selector(position + dz).Z - selector(position - dz).Z
         ) / (2 * delta);
    }
}