using System.Collections.Concurrent;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Components;
using IgdrasilEngine.Engine.Runtime;
using IgdrasilEngine.Engine.Runtime.Tasks;

namespace IgdrasilEngine.Engine.SceneManagement;

public class Collection : GameObject
{
    [SerializableField] [EditInInspector] public bool ExecuteParentSystems;
    [SerializableField] [EditInInspector] public readonly Dictionary<string, Collection> Collections = new();
    
    [SerializableField] [EditInInspector] public readonly List<Entity> Entities = new();
    [SerializableField] [EditInInspector] public readonly List<ECS.System> Systems = new();
    
    private readonly ConcurrentDictionary<(Entity, ECS.System), bool> _status = new();

    public Collection(bool executeParentSystems = true)
    {
        ExecuteParentSystems = executeParentSystems;
    }

    public void Start()
    {
        foreach (var system in Systems)
            ExecuteForAllEntities(
                entity => TaskManager.AddTask(() =>
                {
                    var tuple = new ValueTuple<Entity, ECS.System>(entity, system);
                    if (_status.TryGetValue(tuple, out var value) && value) return;
                    _status[tuple] = true;
                    system.Start(entity);
                    _status[tuple] = false;
                }), false);
        foreach (var (_, collection) in Collections)
            collection.Start();
    }

    public void Update(float delta)
    {
        foreach (var system in Systems)
            ExecuteForAllEntities(
                entity => TaskManager.AddTask(new ExpirableTask(() =>
                {
                    var tuple = new ValueTuple<Entity, ECS.System>(entity, system);
                    if (_status.TryGetValue(tuple, out var value) && value) return;
                    _status[tuple] = true;
                    system.Update(entity, delta);
                    _status[tuple] = false;
                }, () => true, DateTime.Now.AddSeconds(delta * 10))), false);
        foreach (var (_, collection) in Collections)
            collection.Update(delta);
    }

    public void Render(PriorityQueue<(Entity, ECS.System), float> renderOrder)
    {
        foreach (var system in Systems)
            ExecuteForAllEntities(
                entity => TaskManager.AddRenderTask(() =>
                {
                    var data = entity.GetFirstComponent<RenderData>();
                    if (data == null) return;
                    renderOrder.Enqueue((entity, system), -data.ZIndex);
                }), true);
        foreach (var (_, collection) in Collections)
            collection.Render(renderOrder);
    }

    public void End()
    {
        foreach (var system in Systems)
            ExecuteForAllEntities(entity => TaskManager.AddTask(() => system.End(entity)), false);
        foreach (var (_, collection) in Collections)
            collection.End();
    }

    private void ExecuteForAllEntities(Action<Entity> action, bool alwaysForChild)
    {
        Entities.ForEach(action.Invoke);
        
        foreach (var (key, collection) in Collections.Where(pair => alwaysForChild || pair.Value.ExecuteParentSystems))
            collection.ExecuteForAllEntities(action, alwaysForChild);
    }
}