using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace EngineUnitTests;

[TestFixture]
public class MathTests
{
    [Test]
    public void QuaternionTest()
    {
        var random = new Random();
        Assert.Multiple(() =>
        {
            for (var i = 0; i < 1000; i++)
            {
                var vec = new Vector3(random.NextFloat(), random.NextFloat(), random.NextFloat());
                var quaternion = new Quaternion(random.NextFloat(), random.NextFloat(), random.NextFloat(), random.NextFloat());
                var mtx = Matrix4x4.Identity;
                Matrix4x4.Rotate(ref mtx, quaternion);
                var actual = quaternion * vec;
                var computed = new Vector3(mtx * new Vector4(vec));
                Assert.That(computed.X, Is.EqualTo(actual.X).Within(1e-5f), "X");
                Assert.That(computed.Y, Is.EqualTo(actual.Y).Within(1e-5f), "Y");
                Assert.That(computed.Z, Is.EqualTo(actual.Z).Within(1e-5f), "Z");
            } 
        });
    }

    [Test]
    public void SimpleMath()
    {
        
    }
}