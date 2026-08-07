using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilProjectTests.Tests.Unit.Math;

[TestFixture]
public class MathTests
{
    [Test]
    public void QuaternionTest()
    {
        var random = new Random();
        using (Assert.EnterMultipleScope())
        {
            for (var i = 0; i < 1000; i++)
            {
                var vec = new FVector3(random.NextFloat(), random.NextFloat(), random.NextFloat());
                var quaternion = new FQuaternion(random.NextFloat(), random.NextFloat(), random.NextFloat(),
                    random.NextFloat());
                var mtx = FMatrix4x4.Identity;
                FMatrix4x4.Rotate(ref mtx, quaternion);
                var actual = quaternion * vec;
                var computed = new FVector3(mtx * new FVector4(vec));
                Assert.That(computed.X, Is.EqualTo(actual.X).Within(1e-5f), "X");
                Assert.That(computed.Y, Is.EqualTo(actual.Y).Within(1e-5f), "Y");
                Assert.That(computed.Z, Is.EqualTo(actual.Z).Within(1e-5f), "Z");
            }
        }
    }

    [Test]
    public void SimpleMath()
    {
        
    }
}