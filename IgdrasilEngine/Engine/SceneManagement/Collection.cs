using System.Collections.Concurrent;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Runtime;
using IgdrasilEngine.Engine.Runtime.Tasks;
using IgdrasilEngine.Game.Render.Components;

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
                entity => 
                {
                    var tuple = new ValueTuple<Entity, ECS.System>(entity, system);
                    if (_status.TryGetValue(tuple, out var value) && value) return;
                    _status[tuple] = true;
                    system.Start(entity);
                    _status[tuple] = false;
                }, 
                TaskManager.AddTask, false, 1);
        foreach (var (id, collection) in Collections)
            collection.Start();
    }

    public void Update(float delta)
    {
        foreach (var system in Systems)
            ExecuteForAllEntities(
                entity =>
                {
                    var tuple = new ValueTuple<Entity, ECS.System>(entity, system);
                    if (_status.TryGetValue(tuple, out var value) && value) return;
                    _status[tuple] = true;
                    system.Update(entity, delta);
                    _status[tuple] = false;
                },
                TaskManager.AddTask, false, 1);
        foreach (var (id, collection) in Collections)
            collection.Update(delta);
    }
    public void Render(PriorityQueue<(Entity, ECS.System), float> renderOrder)
    {
        foreach (var system in Systems)
            ExecuteForAllEntities(
                entity =>
                {
                    var data = entity.GetFirstComponent<RenderData>();
                    if (data == null) return;
                    renderOrder.Enqueue((entity, system), -data.ZIndex);
                }, 
                TaskManager.AddRenderTask, true, 1);
        foreach (var (id, collection) in Collections)
            collection.Render(renderOrder);
    }
    public void End()
    {
        foreach (var system in Systems)
            ExecuteForAllEntities(
                entity => system.End(entity), 
                TaskManager.AddTask, false, 1);
        foreach (var (_, collection) in Collections)
            collection.End();
    }

    private void ExecuteForAllEntities(Action<Entity> action, Action<ITask> taskAdder, bool alwaysForChild, double expireDeltaTime)
    {
        Entities.ForEach(entity =>
            taskAdder.Invoke(new ExpirableTask(() => action.Invoke(entity), 
                () => true, DateTime.Now.AddSeconds(expireDeltaTime))));
        
        foreach (var (key, collection) in Collections.Where(pair => alwaysForChild || pair.Value.ExecuteParentSystems))
            collection.ExecuteForAllEntities(action, taskAdder, alwaysForChild, expireDeltaTime);
    }
}