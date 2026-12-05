using IgdrasilEngine.Engine.Mathematics.Boxes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Utils.BVH;
using IgdrasilEngine.Engine.Transformables;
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

    [Test]
    public void BatchTransformUpdatesPublishFinalBoundsAfterOutermostCallback()
    {
        var tree = new FBVH3D<FTransform3D>();
        var moving = new FTransform3D();
        var stationary = new FTransform3D { Position = new FVector3(100, 0, 0) };
        tree.Add(moving);
        tree.Add(stationary);
        var before = moving.Location;
        tree.BatchUpdate(() =>
        {
            moving.Position = new FVector3(10, 0, 0);
            tree.BatchUpdate(() => moving.Scale = new FVector3(4, 4, 4));
            Assert.That(moving.Location, Is.SameAs(before), "Nested batches must not rebuild early.");
            moving.Position = new FVector3(20, 0, 0);
        });
        Assert.That(moving.Location, Is.Not.SameAs(before));
        var atEdge = new List<FTransform3D>();
        moving.Location!.CollisionsFwd(new FBox3(new FVector3(21.5f, 0, 0), new FVector3(22.5f, 1, 1)), atEdge);
        Assert.That(atEdge, Does.Contain(moving), "Final stored bounds must include the moved and scaled body.");
        Assert.That(stationary.FindNearest(1), Does.Not.Contain(moving));
    }

    [Test]
    public void FailedBatchRebuildsAndRestoresImmediateUpdates()
    {
        var tree = new FBVH3D<FTransform3D>();
        var item = new FTransform3D();
        tree.Add(item);
        Assert.Throws<InvalidOperationException>((TestDelegate)(() => tree.BatchUpdate(() =>
        {
            item.Position = new FVector3(30, 0, 0);
            throw new InvalidOperationException("Test callback failure");
        })));
        var afterThrow = new List<FTransform3D>();
        item.Location!.CollisionsFwd(item.AABB, afterThrow);
        Assert.That(afterThrow, Does.Contain(item));
        var afterFailure = item.Location;
        item.Position = new FVector3(40, 0, 0);
        Assert.That(item.Location, Is.Not.SameAs(afterFailure));
        var afterMove = new List<FTransform3D>();
        item.Location!.CollisionsFwd(item.AABB, afterMove);
        Assert.That(afterMove, Does.Contain(item));
    }

    [Test]
    public void BatchCanClearAddAndRemoveBodies()
    {
        var tree = new FBVH3D<FTransform3D>();
        var removed = new FTransform3D();
        var retained = new FTransform3D { Position = new FVector3(10, 0, 0) };
        tree.Add(removed);
        tree.BatchUpdate(() =>
        {
            tree.Clear();
            tree.Add(removed);
            tree.Add(retained);
            tree.Remove(removed);
        });
        Assert.That(tree.FindNearest(FVector3.Zero, 100), Is.EqualTo(new[] { retained }));
        var inTree = new List<FTransform3D>();
        retained.Location!.CollisionsFwd(retained.AABB, inTree);
        Assert.That(inTree, Does.Contain(retained));
    }

    [Test]
    public void EmptyBatchDoesNotRebuildAndNullCallbackIsRejected()
    {
        var tree = new FBVH3D<FTransform3D>();
        var item = new FTransform3D();
        tree.Add(item);
        var before = item.Location;
        tree.BatchUpdate(() => { });
        Assert.That(item.Location, Is.SameAs(before));
        Assert.Throws<ArgumentNullException>((TestDelegate)(() => tree.BatchUpdate(null!)));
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