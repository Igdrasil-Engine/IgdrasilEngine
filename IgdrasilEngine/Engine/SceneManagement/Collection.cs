using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Game.Render.Components;

namespace IgdrasilEngine.Engine.SceneManagement;

public class Collection : GameObject
{
    [SerializableField] [EditInInspector] public bool ExecuteParentSystems;
    [SerializableField] [EditInInspector] public readonly Dictionary<string, Collection> Collections = new();
    
    [SerializableField] [EditInInspector] public readonly List<Entity> Entities = new();
    [SerializableField] [EditInInspector] public readonly List<ECS.System> Systems = new();
    
    private readonly Dictionary<(Entity, ECS.System), bool> _status = new();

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
                system.IsParallelStart, false);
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
                system.IsParallelUpdate, false);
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
                false, true);
        foreach (var (id, collection) in Collections)
            collection.Render(renderOrder);
    }
    public void End()
    {
        foreach (var system in Systems)
            ExecuteForAllEntities(
                entity => system.End(entity), 
                system.IsParallelEnd, false);
        foreach (var (id, collection) in Collections)
            collection.End();
    }

    private void ExecuteForAllEntities(Action<Entity> action, bool isParallel, bool alwaysForChild)
    {
        if (isParallel)
        {
            Entities.AsParallel().ForAll(action);
            Collections.Values.AsParallel()
                .Where(collection => alwaysForChild || collection.ExecuteParentSystems)
                .ForAll(collection => collection.ExecuteForAllEntities(action, isParallel, alwaysForChild));
        }
        else
        {
            Entities.ForEach(action);
            foreach (var collection in Collections.Values.Where(collection =>
                         alwaysForChild || collection.ExecuteParentSystems))
                collection.ExecuteForAllEntities(action, isParallel, alwaysForChild);
        }
    }
}