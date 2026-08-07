using IgdrasilEngine.Engine.Mathematics.Boxes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Utils.BVH;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class BvhTests
{
    private static readonly ulong Seed = Random.Shared.NextULong();
    
    [Test]
    public void TestRectFloatBvh()
    {
        var bvh = new FBVH3D<FloatBvhPoint>();
        var random = new Random(Seed);
        var points = CreateShuffledFloatPoints(random);
        foreach (var point in points) bvh.Add(new FloatBvhPoint(point));

        using (Assert.EnterMultipleScope())
        {
            for (var i = 0; i < 100; i++)
            {
                var r = random.NextInt(points.Length);
                var p = points[r];
                var shift = new FVector3(
                    random.NextFloat() - 0.5f,
                    random.NextFloat() - 0.5f,
                    random.NextFloat() - 0.5f
                );
                if (shift.Length > 0.5f) shift = shift.Normalized * 0.5f;
                var nearest = bvh.FindNearest(p + shift, 0.5f);
                Assert.That(nearest.Any(pt => pt.AABB.Min == p), Is.True,
                    $"Nearest points [{string.Join(", ", nearest.Select(p => p.AABB.Min))}] for {shift} is not the same as the original point {p}"
                );
            }
        }
    }
    
    [Test]
    public void TestRectDoubleBvh()
    {
        var bvh = new DBVH3D<DoubleBvhPoint>();
        var random = new Random(Seed);
        var points = CreateShuffledDoublePoints(random);
        foreach (var point in points) bvh.Add(new DoubleBvhPoint(point));

        using (Assert.EnterMultipleScope())
        {
            for (var i = 0; i < 100; i++)
            {
                var r = random.NextInt(points.Length);
                var p = points[r];
                var shift = new DVector3(
                    random.NextDouble() - 0.5,
                    random.NextDouble() - 0.5,
                    random.NextDouble() - 0.5
                );
                if (shift.Length > 0.5) shift = shift.Normalized * 0.5;
                var nearest = bvh.FindNearest(p + shift, 0.5);
                Assert.That(nearest.Any(pt => pt.AABB.Min == p), Is.True,
                    $"Nearest points [{string.Join(", ", nearest.Select(p => p.AABB.Min))}] for {shift} is not the same as the original point {p}"
                );
            }
        }
    }

    private static FVector3[] CreateShuffledFloatPoints(Random random)
    {
        var points = new FVector3[1000];
        for (var z = 0; z < 10; z++)
        for (var y = 0; y < 10; y++)
        for (var x = 0; x < 10; x++)
            points[(x * 10 + y) * 10 + z] = new FVector3(x, y, z);
        
        // Shuffle
        for (var i = 0; i < points.Length; i++)
        {
            var r = random.NextInt(points.Length);
            (points[i], points[r]) = (points[r], points[i]);
        }

        return points;
    }
    private static DVector3[] CreateShuffledDoublePoints(Random random)
    {
        var points = new DVector3[1000];
        for (var z = 0; z < 10; z++)
        for (var y = 0; y < 10; y++)
        for (var x = 0; x < 10; x++)
            points[(x * 10 + y) * 10 + z] = new DVector3(x, y, z);
        
        // Shuffle
        for (var i = 0; i < points.Length; i++)
        {
            var r = random.NextInt(points.Length);
            (points[i], points[r]) = (points[r], points[i]);
        }

        return points;
    }

    public class FloatBvhPoint(FVector3 point) : FBVH3DTransform<FloatBvhPoint>
    {
        public override FBox3 AABB => new(point, point);
    }

    public class DoubleBvhPoint(DVector3 point) : DBVH3DTransform<DoubleBvhPoint>
    {
        public override DBox3 AABB => new(point, point);
    }
}