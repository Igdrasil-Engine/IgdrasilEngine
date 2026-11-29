using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Transformables;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture, NonParallelizable]
public class SceneEntityRemovalTests
{
    [TestCase("Remove"), TestCase("RemoveAt"), TestCase("RemoveAll"), TestCase("Clear"), TestCase("Replace")]
    public void RemovedEntitiesLeaveTheSpatialIndexAndCanBeReattached(string operation)
    {
        var name = "removal-" + Guid.NewGuid().ToString("N");
        var scene = new Scene(); var entity = new Entity();
        var transform = new FTransform3D { Position = new(10, 20, 30) };
        entity.AddComponent(transform); scene.Entities.Add(entity);
        SceneManager.Add(name, scene); SceneManager.Load(name);
        try
        {
            Assert.That(scene.Transforms.FindNearest(new(10, 20, 30), 1), Contains.Item(transform));
            scene.UpdateTransforms(() => {
                switch (operation)
                {
                    case "Remove": scene.Entities.Remove(entity); break;
                    case "RemoveAt": scene.Entities.RemoveAt(0); break;
                    case "RemoveAll": scene.Entities.RemoveAll(e => ReferenceEquals(e, entity)); break;
                    case "Clear": scene.Entities.Clear(); break;
                    case "Replace": scene.Entities[0] = new Entity(); break;
                }
            });
            Assert.That(scene.Transforms.FindNearest(new(10, 20, 30), 1), Does.Not.Contain(transform));
            Assert.That(transform.Location, Is.Null, "Detached transforms must not relocate the old BVH.");
            scene.Entities.Add(entity);
            Assert.That(scene.Transforms.FindNearest(new(10, 20, 30), 1).Count(t => ReferenceEquals(t, transform)), Is.EqualTo(1));
            scene.Entities.Remove(entity);
            entity.RemoveComponent(transform);
            var detached = new FTransform3D { Position = new(10, 20, 30) }; entity.AddComponent(detached);
            Assert.That(scene.Transforms.FindNearest(new(10, 20, 30), 1), Does.Not.Contain(detached), "Removed entities must unsubscribe component mount callbacks.");
        }
        finally { SceneManager.Remove(name); }
    }
}
