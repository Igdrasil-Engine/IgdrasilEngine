using Bifrost.Examples.Benchmarks;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class BenchmarkObjTests
{
    [Test]
    public void QuadProducesTwoTrianglesAndGeneratedUnitNormals()
    {
        using var input = new StringReader("v 0 0 0\nv 2 0 0\nv 2 2 0\nv 0 2 0\nf 1 2 3 4\n\0");
        var mesh = ObjMeshLoader.Load(input);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(mesh.Indices, Is.EqualTo(new uint[] { 0, 1, 2, 0, 2, 3 }));
            Assert.That(mesh.Vertices, Has.Length.EqualTo(4));
            Assert.That(mesh.Vertices[0].Position.X, Is.EqualTo(-1));
            Assert.That(mesh.Vertices[2].Position.Y, Is.EqualTo(1));
            Assert.That(mesh.Vertices.All(v => MathF.Abs(v.Normal.Z - 1) < 0.00001f), Is.True);
        }
    }

    [Test]
    public void RelativeIndicesAndUvSeamsKeepDistinctVertices()
    {
        using var input = new StringReader("v 0 0 0\nv 1 0 0\nv 0 1 0\nvt 0 0\nvt 1 0\nvn 0 0 2\nf -3/1/1 -2/1/1 -1/1/1\nf 1/2/1 2/1/1 3/1/1 # seam\n");
        var mesh = ObjMeshLoader.Load(input);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(mesh.Vertices, Has.Length.EqualTo(4));
            Assert.That(mesh.Indices, Is.EqualTo(new uint[] { 0, 1, 2, 3, 1, 2 }));
            Assert.That(mesh.Vertices[3].UV.X, Is.EqualTo(1));
            Assert.That(mesh.Vertices[3].Normal.Z, Is.EqualTo(1));
        }
    }

    [TestCase("f 0 2 3")]
    [TestCase("f 1 2 4")]
    [TestCase("f -4 -2 -1")]
    [TestCase("f 1 2 3 1 2")]
    public void InvalidFacesFailInsteadOfChangingTheBenchmarkGeometry(string face)
    {
        using var input = new StringReader($"v 0 0 0\nv 1 0 0\nv 0 1 0\n{face}\n");
        Assert.Throws<FormatException>((TestDelegate)(() => ObjMeshLoader.Load(input)));
    }

    [Test]
    public void EmptyGeometryIsRejected()
    {
        using var input = new StringReader("# no faces\nv 0 0 0");
        Assert.Throws<FormatException>((TestDelegate)(() => ObjMeshLoader.Load(input)));
    }
}
