using Bifrost.Examples.Benchmarks;
using System.Text.Json;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class BenchmarkSceneTests
{
    private string _directory = string.Empty;

    [SetUp]
    public void SetUp()
    {
        _directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "BenchmarkScene-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_directory);
    }

    [TearDown]
    public void TearDown() => Directory.Delete(_directory, true);

    [Test]
    public void DifferentGroupsGetDistinctPositionsAndShareIdenticalMeshData()
    {
        var scene = Load("""
            {"groups":[
                {"name":"Large","count":4,"columns":4,"scale":1,"spacing":4},
                {"name":"Small","count":9,"columns":3,"scale":0.1,"spacing":0.4}
            ]}
            """);
        var first = scene.Groups[0]; var second = scene.Groups[1];
        using (Assert.EnterMultipleScope())
        {
            Assert.That(scene.Objects, Is.EqualTo(13));
            Assert.That(scene.TrianglesPerFrame, Is.EqualTo(156));
            Assert.That(scene.Meshes, Has.Count.EqualTo(1));
            Assert.That(first.Mesh, Is.SameAs(second.Mesh));
            Assert.That(first.Positions.Select(p => p.X).ToArray(), Is.EqualTo(new float[] { -6, -2, 2, 6 }));
            Assert.That(second.Positions.Select(p => (p.X, p.Y, p.Z)).Distinct().Count(), Is.EqualTo(9));
            var largeRadius = MathF.Sqrt(3); var smallRadius = largeRadius * 0.1f;
            Assert.That(second.Positions.Max(p => p.Y) + smallRadius,
                Is.LessThanOrEqualTo(first.Positions.Min(p => p.Y) - largeRadius - 1 + 0.00001f));
        }
    }

    [Test]
    public void AutoFitContainsAllRotationsOfEveryObjectAndExtendsFarPlane()
    {
        var scene = Load("""
            {"groupGap":5,"fitMargin":1.2,"groups":[
                {"count":4,"columns":4,"scale":3,"spacing":12,"x":20,"z":-200},
                {"count":1000,"columns":40,"scale":0.2,"spacing":0.8,"x":-10,"y":-5,"z":10}
            ]}
            """);
        var tangent = MathF.Tan(50 * MathF.PI / 360);
        foreach (var group in scene.Groups)
        {
            var radius = MathF.Sqrt(3) * group.Scale;
            foreach (var p in group.Positions)
            {
                var closestDepth = scene.CameraTarget.Z + scene.CameraDistance - p.Z - radius;
                Assert.That(closestDepth, Is.GreaterThan(0.1f));
                Assert.That(MathF.Abs(p.X - scene.CameraTarget.X) + radius, Is.LessThan(closestDepth * tangent * 1.5f));
                Assert.That(MathF.Abs(p.Y - scene.CameraTarget.Y) + radius, Is.LessThan(closestDepth * tangent));
                Assert.That(scene.CameraTarget.Z + scene.CameraDistance - p.Z + radius, Is.LessThan(scene.FarPlane));
            }
        }
        Assert.That(scene.FarPlane, Is.GreaterThan(100));
        Assert.That(scene.View.M03, Is.EqualTo(-scene.CameraTarget.X));
        Assert.That(scene.View.M13, Is.EqualTo(-scene.CameraTarget.Y));
        Assert.That(scene.View.M23, Is.EqualTo(-scene.CameraTarget.Z - scene.CameraDistance));
    }

    [Test]
    public void SceneMultiplierRebuildsPlacementAndScalesEveryGroupCount()
    {
        var scene = Load("""
            {"groups":[
                {"count":4,"columns":4},
                {"count":4,"columns":4},
                {"count":1000,"columns":40,"scale":0.05,"spacing":0.2}
            ]}
            """, "--scene-multiplier", "2");
        Assert.That(scene.Groups.Select(g => g.Count), Is.EqualTo(new[] { 8, 8, 2000 }));
        Assert.That(scene.Objects, Is.EqualTo(2016));
        Assert.That(scene.Name, Is.EqualTo("Mixed scene ×2"));
        Assert.That(scene.TrianglesPerFrame, Is.EqualTo(24192));
        Assert.That(scene.Groups.SelectMany(g => g.Positions).Count(), Is.EqualTo(2016));
    }

    [Test]
    public void RelativeMeshPathsResolveAgainstSceneAndLoadOnlyOnce()
    {
        File.WriteAllText(Path.Combine(_directory, "triangle.obj"), "v 0 0 0\nv 1 0 0\nv 0 1 0\nf 1 2 3");
        var scene = Load("""{"groups":[{"mesh":"triangle.obj","count":2},{"mesh":"./triangle.obj","count":3}]}""");
        Assert.That(scene.Meshes, Has.Count.EqualTo(1));
        Assert.That(scene.Groups[0].Mesh, Is.SameAs(scene.Groups[1].Mesh));
        Assert.That(scene.TrianglesPerFrame, Is.EqualTo(5));
    }

    [Test]
    public void DisabledGroupsDoNotLoadTheirMissingMeshes()
    {
        var scene = Load("""{"groups":[{"mesh":"missing.obj","count":0},{"count":1}]}""");
        Assert.That(scene.Groups, Has.Count.EqualTo(1));
        Assert.That(scene.Objects, Is.EqualTo(1));
        Assert.That(scene.Meshes, Has.Count.EqualTo(1));
    }

    [TestCase("""{"groups":[{"count":1,"scale":0}]}""")]
    [TestCase("""{"groups":[{"count":1,"spacing":-1}]}""")]
    [TestCase("""{"groups":[{"count":1,"columns":-1}]}""")]
    [TestCase("""{"groupGap":-1,"groups":[{"count":1}]}""")]
    [TestCase("""{"fitMargin":0.5,"groups":[{"count":1}]}""")]
    [TestCase("""{"cameraDistance":0.1,"groups":[{"count":1}]}""")]
    public void InvalidLayoutParametersAreRejected(string json) =>
        Assert.Throws<FormatException>((TestDelegate)(() => Load(json)));

    [TestCase("""{"groups":[{"count":0}]}""")]
    [TestCase("""{"groups":[{"count":10000},{"count":1}]}""")]
    public void EmptyOrOversizedSceneIsRejectedBeforeLoadingMeshes(string json) =>
        Assert.Throws<ArgumentOutOfRangeException>((TestDelegate)(() => Load(json)));

    [Test]
    public void MultiplicationCannotOverflowOrBypassTheObjectLimit() =>
        Assert.Throws<ArgumentOutOfRangeException>((TestDelegate)(() => Load("""{"groups":[{"count":10000}]}""", "--scene-multiplier", "2147483647")));

    [Test]
    public void TyposInTheDescriptionAreRejected() =>
        Assert.Throws<JsonException>((TestDelegate)(() => Load("""{"groups":[{"countt":100}]}""")));

    [Test]
    public void SceneAndSingleMeshArgumentsCannotSilentlyOverrideEachOther() =>
        Assert.Throws<ArgumentException>((TestDelegate)(() => new BenchmarkScene(["--scene", "unused.json", "--objects", "4"])));

    [Test]
    public void ExistingSingleMeshLayoutAndCameraArePreserved()
    {
        var scene = new BenchmarkScene(["--objects", "4", "--static"]);
        Assert.That(scene.Objects, Is.EqualTo(4));
        Assert.That(scene.Groups, Has.Count.EqualTo(1));
        Assert.That(scene.Meshes, Has.Count.EqualTo(1));
        Assert.That(scene.Groups[0].Scale, Is.EqualTo(0.425f));
        Assert.That(scene.Groups[0].Positions[0].X, Is.EqualTo(-0.675f));
        Assert.That(scene.Groups[0].Positions[0].Y, Is.EqualTo(0.675f));
        Assert.That(scene.View.M23, Is.EqualTo(-5));
        Assert.That(scene.FarPlane, Is.EqualTo(100));
        Assert.That(scene.Static, Is.True);
    }

    private BenchmarkScene Load(string json, params string[] extraArgs)
    {
        var path = Path.Combine(_directory, "scene.json");
        File.WriteAllText(path, json);
        return new BenchmarkScene(["--scene", path, ..extraArgs]);
    }
}
